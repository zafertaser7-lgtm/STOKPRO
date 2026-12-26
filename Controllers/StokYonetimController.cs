
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;
using StokSiparisYonetim.Api.ViewModels;
using System.Data;

namespace StokSiparisYonetim.Api.Controllers
{
    public class StokYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public StokYonetimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? arama,
            string? hareketTuru,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            var sorgu = _context.StokHareketleri
                .AsNoTracking()
                .Include(x => x.Urun)
                .AsQueryable();

            // Ürün adı veya sipariş numarasına göre arama
            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();

                if (int.TryParse(arama, out int siparisNo))
                {
                    sorgu = sorgu.Where(x =>
                        x.Urun!.UrunAdi.Contains(arama) ||
                        x.SiparisId == siparisNo);
                }
                else
                {
                    sorgu = sorgu.Where(x =>
                        x.Urun!.UrunAdi.Contains(arama));
                }
            }

            // Hareket türüne göre filtreleme
            if (hareketTuru == "Giriş" || hareketTuru == "Çıkış")
            {
                sorgu = sorgu.Where(x =>
                    x.HareketTuru == hareketTuru);
            }
            else
            {
                hareketTuru = "";
            }

            // Başlangıç tarihi
            if (baslangicTarihi.HasValue)
            {
                var baslangic = baslangicTarihi.Value.Date;

                sorgu = sorgu.Where(x =>
                    x.IslemTarihi >= baslangic);
            }

            // Bitiş tarihi (günün tamamını kapsar)
            if (bitisTarihi.HasValue)
            {
                var bitis = bitisTarihi.Value.Date.AddDays(1);

                sorgu = sorgu.Where(x =>
                    x.IslemTarihi < bitis);
            }

            var hareketler = await sorgu
                .OrderByDescending(x => x.IslemTarihi)
                .ToListAsync();

            ViewBag.Arama = arama;
            ViewBag.HareketTuru = hareketTuru;
            ViewBag.BaslangicTarihi =
                baslangicTarihi?.ToString("yyyy-MM-dd");
            ViewBag.BitisTarihi =
                bitisTarihi?.ToString("yyyy-MM-dd");

            ViewBag.ToplamKayit = hareketler.Count;
            ViewBag.ToplamGiris = hareketler
                .Where(x => x.HareketTuru == "Giriş")
                .Sum(x => (long)x.Miktar);

            ViewBag.ToplamCikis = hareketler
                .Where(x => x.HareketTuru == "Çıkış")
                .Sum(x => (long)x.Miktar);

            return View(hareketler);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await UrunListesiniHazirla();

            return View(new StokHareketiOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StokHareketiOlusturViewModel model)
        {
            if (model.HareketTuru != "Giriş" &&
                model.HareketTuru != "Çıkış")
            {
                ModelState.AddModelError(
                    nameof(model.HareketTuru),
                    "Geçersiz stok hareketi türü.");
            }

            if (!ModelState.IsValid)
            {
                await UrunListesiniHazirla();
                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var urun = await _context.Urunler
                    .FirstOrDefaultAsync(x => x.Id == model.UrunId);

                if (urun == null)
                {
                    ModelState.AddModelError(
                        nameof(model.UrunId),
                        "Seçilen ürün bulunamadı.");

                    await transaction.RollbackAsync();
                    await UrunListesiniHazirla();

                    return View(model);
                }

                int oncekiStok = urun.StokMiktari;
                int sonrakiStok;

                if (model.HareketTuru == "Giriş")
                {
                    if (model.Miktar > int.MaxValue - oncekiStok)
                    {
                        ModelState.AddModelError(
                            nameof(model.Miktar),
                            "Stok miktarı izin verilen sınırı aşıyor.");

                        await transaction.RollbackAsync();
                        await UrunListesiniHazirla();

                        return View(model);
                    }

                    sonrakiStok = oncekiStok + model.Miktar;
                }
                else
                {
                    if (model.Miktar > oncekiStok)
                    {
                        ModelState.AddModelError(
                            nameof(model.Miktar),
                            "Yetersiz stok. Mevcut stok: " + oncekiStok);

                        await transaction.RollbackAsync();
                        await UrunListesiniHazirla();

                        return View(model);
                    }

                    sonrakiStok = oncekiStok - model.Miktar;
                }

                urun.StokMiktari = sonrakiStok;

                var hareket = new StokHareketi
                {
                    UrunId = urun.Id,
                    HareketTuru = model.HareketTuru,
                    Miktar = model.Miktar,
                    OncekiStok = oncekiStok,
                    SonrakiStok = sonrakiStok,
                    IslemNedeni = model.HareketTuru == "Giriş"
                        ? "Manuel Stok Girişi"
                        : "Manuel Stok Çıkışı",
                    Aciklama = string.IsNullOrWhiteSpace(model.Aciklama)
                        ? null
                        : model.Aciklama.Trim(),
                    IslemTarihi = DateTime.Now
                };

                _context.StokHareketleri.Add(hareket);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basarili"] =
                    "Stok işlemi başarıyla kaydedildi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                TempData["Hata"] =
                    "Stok işlemi sırasında beklenmeyen bir hata oluştu.";

                await UrunListesiniHazirla();
                return View(model);
            }
        }

        private async Task UrunListesiniHazirla()
        {
            var urunler = await _context.Urunler
                .AsNoTracking()
                .OrderBy(x => x.UrunAdi)
                .Select(x => new
                {
                    x.Id,
                    x.UrunAdi,
                    x.StokMiktari
                })
                .ToListAsync();

            ViewBag.Urunler = urunler.Select(x =>
                new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.UrunAdi} (Mevcut stok: {x.StokMiktari})"
                }).ToList();
        }
    }
}
