
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporlamaController : Controller
    {
        private readonly AppDbContext _context;

        public RaporlamaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            var baslangic = baslangicTarihi?.Date
                ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            var bitis = bitisTarihi?.Date ?? DateTime.Today;

            if (bitis < baslangic)
            {
                TempData["Hata"] = "Bitiş tarihi başlangıç tarihinden önce olamaz.";
                bitis = baslangic;
            }

            var model = await RaporuHazirla(baslangic, bitis);

            return View(model);
        }

        private async Task<RaporlamaViewModel> RaporuHazirla(
            DateTime baslangic,
            DateTime bitis)
        {
            var bitisSiniri = bitis.AddDays(1);

            var siparisler = _context.Siparisler
                .AsNoTracking()
                .Where(s =>
                    s.SiparisTarihi >= baslangic &&
                    s.SiparisTarihi < bitisSiniri);

            var iptalSiparisler = siparisler
                .Where(s => s.Durum.Contains("İptal"));

            var aktifSiparisler = siparisler
                .Where(s => !s.Durum.Contains("İptal"));

            var model = new RaporlamaViewModel
            {
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis
            };

            model.ToplamSiparis = await aktifSiparisler.CountAsync();

            model.IptalSiparis = await iptalSiparisler.CountAsync();

            model.TamamlananSiparis = await aktifSiparisler
                .CountAsync(s => s.Durum == "Tamamlandı");

            model.ToplamSatis = await aktifSiparisler
                .SumAsync(s => (decimal?)s.ToplamTutar) ?? 0m;

            model.OrtalamaSiparisTutari = model.ToplamSiparis > 0
                ? model.ToplamSatis / model.ToplamSiparis
                : 0m;

            var stokHareketleri = _context.StokHareketleri
                .AsNoTracking()
                .Where(h =>
                    h.IslemTarihi >= baslangic &&
                    h.IslemTarihi < bitisSiniri);

            model.ToplamStokGirisi = await stokHareketleri
                .Where(h => h.HareketTuru == "Giriş")
                .SumAsync(h => (int?)h.Miktar) ?? 0;

            model.ToplamStokCikisi = await stokHareketleri
                .Where(h => h.HareketTuru == "Çıkış")
                .SumAsync(h => (int?)h.Miktar) ?? 0;

            model.StokHareketOzetleri = await stokHareketleri
                .GroupBy(h => h.HareketTuru)
                .Select(g => new StokHareketOzetViewModel
                {
                    HareketTuru = g.Key,
                    ToplamAdet = g.Sum(h => h.Miktar),
                    IslemSayisi = g.Count()
                })
                .ToListAsync();

            model.EnCokSatilanUrunler = await _context.SiparisDetaylari
                .AsNoTracking()
                .Where(d =>
                    d.Siparis != null &&
                    d.Siparis.SiparisTarihi >= baslangic &&
                    d.Siparis.SiparisTarihi < bitisSiniri &&
                    !d.Siparis.Durum.Contains("İptal"))
                .GroupBy(d => new
                {
                    d.UrunId,
                    d.Urun.UrunAdi
                })
                .Select(g => new EnCokSatilanUrunViewModel
                {
                    UrunAdi = g.Key.UrunAdi,
                    ToplamAdet = g.Sum(d => d.Adet),
                    ToplamTutar = g.Sum(d => d.Adet * d.BirimFiyat)
                })
                .OrderByDescending(u => u.ToplamAdet)
                .Take(10)
                .ToListAsync();

            return model;
        }

        public async Task<IActionResult> ExcelRaporuIndir(
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            var baslangic = baslangicTarihi?.Date
                ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            var bitis = bitisTarihi?.Date ?? DateTime.Today;

            if (bitis < baslangic)
            {
                TempData["Hata"] = "Bitiş tarihi başlangıç tarihinden önce olamaz.";

                return RedirectToAction(nameof(Index), new
                {
                    baslangicTarihi = baslangic,
                    bitisTarihi = baslangic
                });
            }

            var model = await RaporuHazirla(baslangic, bitis);

            var csv = new StringBuilder();

            csv.AppendLine("STOKPRO RAPORLAMA");
            csv.AppendLine($"Rapor Başlangıcı;{baslangic:dd.MM.yyyy}");
            csv.AppendLine($"Rapor Bitişi;{bitis:dd.MM.yyyy}");
            csv.AppendLine();

            csv.AppendLine("GENEL ÖZET");
            csv.AppendLine("Gösterge;Değer");
            csv.AppendLine($"Toplam Sipariş;{model.ToplamSiparis}");
            csv.AppendLine($"İptal Sipariş;{model.IptalSiparis}");
            csv.AppendLine($"Tamamlanan Sipariş;{model.TamamlananSiparis}");
            csv.AppendLine($"Toplam Satış;{model.ToplamSatis.ToString("F2", CultureInfo.InvariantCulture)}");
            csv.AppendLine($"Ortalama Sipariş;{model.OrtalamaSiparisTutari.ToString("F2", CultureInfo.InvariantCulture)}");
            csv.AppendLine($"Stok Girişi;{model.ToplamStokGirisi}");
            csv.AppendLine($"Stok Çıkışı;{model.ToplamStokCikisi}");
            csv.AppendLine();

            csv.AppendLine("EN ÇOK SATILAN ÜRÜNLER");
            csv.AppendLine("Ürün;Satılan Adet;Toplam Tutar");

            foreach (var urun in model.EnCokSatilanUrunler)
            {
                csv.AppendLine(
                    $"{CsvAlaniniDuzenle(urun.UrunAdi)};" +
                    $"{urun.ToplamAdet};" +
                    $"{urun.ToplamTutar.ToString("F2", CultureInfo.InvariantCulture)}");
            }

            csv.AppendLine();
            csv.AppendLine("STOK HAREKETLERİ");
            csv.AppendLine("Hareket Türü;Toplam Adet;İşlem Sayısı");

            foreach (var hareket in model.StokHareketOzetleri)
            {
                csv.AppendLine(
                    $"{CsvAlaniniDuzenle(hareket.HareketTuru)};" +
                    $"{hareket.ToplamAdet};" +
                    $"{hareket.IslemSayisi}");
            }

            var icerik = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            var dosyaAdi =
                $"STOKPRO_Rapor_{baslangic:yyyyMMdd}_{bitis:yyyyMMdd}.csv";

            return File(icerik, "text/csv; charset=utf-8", dosyaAdi);
        }

        private static string CsvAlaniniDuzenle(string? deger)
        {
            if (string.IsNullOrEmpty(deger))
                return string.Empty;

            return "\"" + deger.Replace("\"", "\"\"") + "\"";
        }
    }
}
