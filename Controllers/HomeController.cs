using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AnaSayfaViewModel();

            // Genel istatistikler
            model.ToplamUrun = await _context.Urunler
                .CountAsync();

            model.ToplamMusteri = await _context.Musteriler
                .CountAsync();

            model.ToplamSiparis = await _context.Siparisler
                .CountAsync();

            model.ToplamStok = await _context.Urunler
                .SumAsync(u => u.StokMiktari);

            // Toplam stok değeri
            model.ToplamStokDegeri = await _context.Urunler
                .SumAsync(u => (decimal?)(u.Fiyat * u.StokMiktari)) ?? 0m;

            // Sipariş durumları
            model.BekleyenSiparis = await _context.Siparisler
                .CountAsync(s => s.Durum == "Beklemede");

            model.HazirlananSiparis = await _context.Siparisler
                .CountAsync(s => s.Durum == "Hazırlanıyor");

            model.TamamlananSiparis = await _context.Siparisler
                .CountAsync(s => s.Durum == "Tamamlandı");

            // Kritik stoklar: 5 ve altı
            model.KritikStokUrunleri = await _context.Urunler
                .AsNoTracking()
                .Where(u => u.StokMiktari <= 5)
                .OrderBy(u => u.StokMiktari)
                .Take(6)
                .Select(u => new KritikStokViewModel
                {
                    UrunId = u.Id,
                    UrunAdi = u.UrunAdi,
                    StokMiktari = u.StokMiktari
                })
                .ToListAsync();

            model.KritikStokSayisi = await _context.Urunler
                .CountAsync(u => u.StokMiktari <= 5);

            // Son siparişler
            model.SonSiparisler = await _context.Siparisler
                .AsNoTracking()
                .Include(s => s.Musteri)
                .OrderByDescending(s => s.SiparisTarihi)
                .Take(6)
                .Select(s => new SonSiparisViewModel
                {
                    SiparisId = s.Id,
                    MusteriAdi = s.Musteri != null
                        ? s.Musteri.AdSoyad
                        : "Bilinmeyen Müşteri",
                    SiparisTarihi = s.SiparisTarihi,
                    ToplamTutar = s.ToplamTutar,
                    Durum = s.Durum
                })
                .ToListAsync();

            // Son stok hareketleri
            model.SonStokHareketleri = await _context.StokHareketleri
                .AsNoTracking()
                .Include(h => h.Urun)
                .OrderByDescending(h => h.IslemTarihi)
                .Take(6)
                .Select(h => new SonStokHareketiViewModel
                {
                    UrunAdi = h.Urun != null
                        ? h.Urun.UrunAdi
                        : "Bilinmeyen Ürün",
                    HareketTuru = h.HareketTuru,
                    Miktar = h.Miktar,
                    IslemTarihi = h.IslemTarihi,
                    IslemNedeni = h.IslemNedeni,
                    SiparisId = h.SiparisId
                })
                .ToListAsync();

            return View(model);
        }
    }
}