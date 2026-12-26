
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    public class SiparisYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public SiparisYonetimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var siparisler = await _context.Siparisler
                .AsNoTracking()
                .Include(s => s.Musteri)
                .OrderByDescending(s => s.SiparisTarihi)
                .ToListAsync();

            return View(siparisler);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new SiparisOlusturViewModel
            {
                Urunler = new List<SiparisUrunSatiriViewModel>
                {
                    new SiparisUrunSatiriViewModel { Adet = 1 }
                }
            };

            await SecimListeleriniHazirla(model.MusteriId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SiparisOlusturViewModel model)
        {
            model.Urunler ??= new List<SiparisUrunSatiriViewModel>();

            bool musteriVar = await _context.Musteriler
                .AnyAsync(m => m.Id == model.MusteriId);

            if (!musteriVar)
            {
                ModelState.AddModelError(
                    nameof(model.MusteriId),
                    "Lütfen geçerli bir müşteri seçiniz.");
            }

            if (model.Urunler.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.Urunler),
                    "Siparişe en az bir ürün eklemelisiniz.");
            }

            for (int i = 0; i < model.Urunler.Count; i++)
            {
                var satir = model.Urunler[i];

                if (satir.UrunId <= 0)
                {
                    ModelState.AddModelError(
                        $"Urunler[{i}].UrunId",
                        "Lütfen ürün seçiniz.");
                }

                if (satir.Adet <= 0)
                {
                    ModelState.AddModelError(
                        $"Urunler[{i}].Adet",
                        "Ürün adedi en az 1 olmalıdır.");
                }
            }

            if (!ModelState.IsValid)
            {
                await SecimListeleriniHazirla(model.MusteriId);
                return View(model);
            }

            var urunGruplari = model.Urunler
                .GroupBy(u => u.UrunId)
                .Select(grup => new
                {
                    UrunId = grup.Key,
                    Adet = grup.Sum(u => (long)u.Adet)
                })
                .ToList();

            if (urunGruplari.Any(u => u.Adet > int.MaxValue))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bir ürün için girilen toplam adet sınırı aşıyor.");

                await SecimListeleriniHazirla(model.MusteriId);
                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var urunIdleri = urunGruplari
                .Select(u => u.UrunId)
                .ToList();

            var veritabanindakiUrunler = await _context.Urunler
                .Where(u => urunIdleri.Contains(u.Id))
                .OrderBy(u => u.Id)
                .ToListAsync();

            if (veritabanindakiUrunler.Count != urunGruplari.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Seçilen ürünlerden bazıları artık mevcut değil.");

                await transaction.RollbackAsync();
                await SecimListeleriniHazirla(model.MusteriId);
                return View(model);
            }

            foreach (var grup in urunGruplari)
            {
                var urun = veritabanindakiUrunler
                    .First(u => u.Id == grup.UrunId);

                if (urun.StokMiktari < grup.Adet)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        $"{urun.UrunAdi} için yeterli stok bulunmuyor. " +
                        $"Mevcut stok: {urun.StokMiktari}");

                    await transaction.RollbackAsync();
                    await SecimListeleriniHazirla(model.MusteriId);
                    return View(model);
                }
            }

            var yeniSiparis = new Siparis
            {
                MusteriId = model.MusteriId,
                SiparisTarihi = DateTime.Now,
                Durum = "Beklemede",
                ToplamTutar = 0
            };

            foreach (var grup in urunGruplari)
            {
                var urun = veritabanindakiUrunler
                    .First(u => u.Id == grup.UrunId);

                int adet = (int)grup.Adet;
                int oncekiStok = urun.StokMiktari;
                int sonrakiStok = oncekiStok - adet;

                var detay = new SiparisDetayi
                {
                    UrunId = urun.Id,
                    Adet = adet,
                    BirimFiyat = urun.Fiyat
                };

                yeniSiparis.SiparisDetaylari.Add(detay);
                yeniSiparis.ToplamTutar += urun.Fiyat * adet;

                urun.StokMiktari = sonrakiStok;

                // Sipariş kaynaklı otomatik stok çıkışı.
                var stokHareketi = new StokHareketi
                {
                    UrunId = urun.Id,
                    Siparis = yeniSiparis,
                    HareketTuru = "Çıkış",
                    Miktar = adet,
                    OncekiStok = oncekiStok,
                    SonrakiStok = sonrakiStok,
                    IslemNedeni = "Sipariş Çıkışı",
                    Aciklama = $"Sipariş oluşturuldu.",
                    IslemTarihi = DateTime.Now
                };

                _context.StokHareketleri.Add(stokHareketi);
            }

            _context.Siparisler.Add(yeniSiparis);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["BasariMesaji"] =
                "Sipariş oluşturuldu, stoklar güncellendi ve stok hareketleri kaydedildi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var siparis = await _context.Siparisler
                .AsNoTracking()
                .Include(s => s.Musteri)
                .Include(s => s.SiparisDetaylari)
                    .ThenInclude(sd => sd.Urun)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (siparis == null)
            {
                return NotFound();
            }

            return View(siparis);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(
            int id,
            string yeniDurum)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var siparis = await _context.Siparisler
                .FirstOrDefaultAsync(s => s.Id == id);

            if (siparis == null)
            {
                await transaction.RollbackAsync();
                return NotFound();
            }

            string? sonrakiDurum = siparis.Durum switch
            {
                "Beklemede" => "Hazırlanıyor",
                "Hazırlanıyor" => "Tamamlandı",
                _ => null
            };

            if (sonrakiDurum == null)
            {
                await transaction.RollbackAsync();

                TempData["HataMesaji"] =
                    "Tamamlanmış veya iptal edilmiş siparişin durumu değiştirilemez.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (yeniDurum != sonrakiDurum)
            {
                await transaction.RollbackAsync();

                TempData["HataMesaji"] =
                    $"Bu sipariş yalnızca '{sonrakiDurum}' durumuna geçirilebilir.";

                return RedirectToAction(nameof(Details), new { id });
            }

            siparis.Durum = sonrakiDurum;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["BasariMesaji"] =
                $"Sipariş durumu '{sonrakiDurum}' olarak güncellendi.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var siparis = await _context.Siparisler
                .Include(s => s.SiparisDetaylari)
                    .ThenInclude(sd => sd.Urun)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (siparis == null)
            {
                await transaction.RollbackAsync();
                return NotFound();
            }

            if (siparis.Durum == "İptal Edildi")
            {
                await transaction.RollbackAsync();

                TempData["HataMesaji"] =
                    "Bu sipariş zaten iptal edilmiş.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (siparis.Durum == "Tamamlandı")
            {
                await transaction.RollbackAsync();

                TempData["HataMesaji"] =
                    "Tamamlanmış sipariş iptal edilemez.";

                return RedirectToAction(nameof(Details), new { id });
            }

            foreach (var detay in siparis.SiparisDetaylari)
            {
                var urun = detay.Urun;

                int oncekiStok = urun.StokMiktari;

                if (detay.Adet > int.MaxValue - oncekiStok)
                {
                    await transaction.RollbackAsync();

                    TempData["HataMesaji"] =
                        $"{urun.UrunAdi} için stok iadesi sınırı aşıyor.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                int sonrakiStok = oncekiStok + detay.Adet;

                urun.StokMiktari = sonrakiStok;

                // Sipariş iptalinden kaynaklanan otomatik stok girişi.
                var stokHareketi = new StokHareketi
                {
                    UrunId = urun.Id,
                    SiparisId = siparis.Id,
                    HareketTuru = "Giriş",
                    Miktar = detay.Adet,
                    OncekiStok = oncekiStok,
                    SonrakiStok = sonrakiStok,
                    IslemNedeni = "Sipariş İptali İade",
                    Aciklama = $"#{siparis.Id} numaralı sipariş iptal edildi.",
                    IslemTarihi = DateTime.Now
                };

                _context.StokHareketleri.Add(stokHareketi);
            }

            siparis.Durum = "İptal Edildi";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["BasariMesaji"] =
                "Sipariş iptal edildi, stoklar iade edildi ve stok hareketleri kaydedildi.";

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task SecimListeleriniHazirla(int? musteriId = null)
        {
            var musteriler = await _context.Musteriler
                .AsNoTracking()
                .OrderBy(m => m.AdSoyad)
                .ToListAsync();

            var urunler = await _context.Urunler
                .AsNoTracking()
                .OrderBy(u => u.UrunAdi)
                .ToListAsync();

            ViewBag.Musteriler = new SelectList(
                musteriler,
                "Id",
                "AdSoyad",
                musteriId);

            ViewBag.Urunler = urunler;
        }
    }
}
