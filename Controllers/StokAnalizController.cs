using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;
using StokSiparisYonetim.Api.Services;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class StokAnalizController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StokAnalizController> _logger;

        public StokAnalizController(
            AppDbContext context,
            ILogger<StokAnalizController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var simdi = DateTime.Now;
                var son30Gun = simdi.AddDays(-30);
                var son60Gun = simdi.AddDays(-60);

                // Son 30 gündeki gerçek stok çıkışları.
                var son30GunCikislar = await _context.StokHareketleri
                    .AsNoTracking()
                    .Where(h => h.HareketTuru == "Çıkış" &&
                                h.IslemTarihi >= son30Gun &&
                                h.IslemTarihi <= simdi)
                    .GroupBy(h => h.UrunId)
                    .Select(g => new
                    {
                        UrunId = g.Key,
                        ToplamCikis = g.Sum(h => h.Miktar)
                    })
                    .ToDictionaryAsync(x => x.UrunId, x => x.ToplamCikis);

                // Her ürünün geçmişteki en son çıkış tarihi.
                var sonCikisTarihleri = await _context.StokHareketleri
                    .AsNoTracking()
                    .Where(h => h.HareketTuru == "Çıkış")
                    .GroupBy(h => h.UrunId)
                    .Select(g => new
                    {
                        UrunId = g.Key,
                        SonCikisTarihi = g.Max(h => h.IslemTarihi)
                    })
                    .ToDictionaryAsync(x => x.UrunId, x => (DateTime?)x.SonCikisTarihi);

                // Ürün ve tedarikçi bilgileri mevcut ilişkilerden okunur.
                var urunKayitlari = await _context.Urunler
                    .AsNoTracking()
                    .Select(u => new
                    {
                        UrunId = u.Id,
                        u.TedarikciId,
                        u.UrunAdi,
                        u.StokMiktari,
                        u.Fiyat,
                        TedarikciAdi = u.Tedarikci != null
                            ? u.Tedarikci.FirmaAdi
                            : "Tedarikçi belirtilmemiş"
                    })
                    .OrderBy(u => u.UrunAdi)
                    .ToListAsync();

                var analiz = new StokAnalizViewModel
                {
                    AnalizTarihi = simdi,
                    AnalizGunSayisi = 30,
                    ToplamUrun = urunKayitlari.Count
                };

                foreach (var urun in urunKayitlari)
                {
                    son30GunCikislar.TryGetValue(urun.UrunId, out var son30GunCikis);
                    sonCikisTarihleri.TryGetValue(urun.UrunId, out var sonCikisTarihi);

                    var tahmin = StokTahminHesaplayici.Hesapla(
                        urun.StokMiktari,
                        son30GunCikis,
                        30,
                        30);

                    var gunlukOrtalama = tahmin.GunlukOrtalamaCikis;
                    var tahminiTukenmeGunu = tahmin.TahminiTukenmeGunu;
                    var stokPili = tahmin.StokPiliYuzdesi;
                    var onerilenAdet = tahmin.OnerilenSiparisAdedi;

                    // 60 günden eski son çıkışı olan ve hâlâ stoğu bulunan ürünler uyuyan stok sayılır.
                    var uyuyanStok = urun.StokMiktari > 0 &&
                                     sonCikisTarihi.HasValue &&
                                     sonCikisTarihi.Value < son60Gun;

                    string durum;
                    string durumCss;

                    if (urun.StokMiktari <= 0)
                    {
                        durum = "Stokta Yok";
                        durumCss = "kritik";
                    }
                    else if (uyuyanStok)
                    {
                        durum = "Uyuyan Stok";
                        durumCss = "uyuyan";
                    }
                    else if (tahminiTukenmeGunu.HasValue && tahminiTukenmeGunu.Value <= 7)
                    {
                        durum = "Kritik";
                        durumCss = "kritik";
                    }
                    else if (tahminiTukenmeGunu.HasValue && tahminiTukenmeGunu.Value <= 15)
                    {
                        durum = "Yaklaşıyor";
                        durumCss = "uyari";
                    }
                    else if (!sonCikisTarihi.HasValue)
                    {
                        durum = "Çıkış Kaydı Yok";
                        durumCss = "bilgi";
                    }
                    else
                    {
                        durum = "Normal";
                        durumCss = "normal";
                    }

                    analiz.Urunler.Add(new StokAnalizUrunViewModel
                    {
                        UrunId = urun.UrunId,
                        TedarikciId = urun.TedarikciId,
                        UrunAdi = urun.UrunAdi,
                        StokMiktari = urun.StokMiktari,
                        BirimFiyat = urun.Fiyat,
                        Son30GunCikisAdedi = son30GunCikis,
                        GunlukOrtalamaCikis = Math.Round(gunlukOrtalama, 2),
                        TahminiTukenmeGunu = tahminiTukenmeGunu,
                        SonCikisTarihi = sonCikisTarihi,
                        TedarikciAdi = urun.TedarikciAdi,
                        StokPiliYuzdesi = stokPili,
                        OnerilenSiparisAdedi = onerilenAdet,
                        Durum = durum,
                        DurumCss = durumCss
                    });
                }

                analiz.KritikUrunler = analiz.Urunler
                    .Where(u => u.Durum == "Kritik" || u.Durum == "Stokta Yok")
                    .OrderBy(u => u.TahminiTukenmeGunu ?? 0)
                    .ThenBy(u => u.StokMiktari)
                    .ToList();

                analiz.UyuyanUrunler = analiz.Urunler
                    .Where(u => u.Durum == "Uyuyan Stok")
                    .OrderBy(u => u.SonCikisTarihi)
                    .ToList();

                analiz.SiparisOnerileri = analiz.Urunler
                    .Where(u => u.OnerilenSiparisAdedi > 0)
                    .OrderBy(u => u.TahminiTukenmeGunu ?? int.MaxValue)
                    .ToList();

                analiz.KritikUrunSayisi = analiz.KritikUrunler.Count;
                analiz.YaklasanTukenmeSayisi = analiz.Urunler.Count(u =>
                    u.TahminiTukenmeGunu.HasValue &&
                    u.TahminiTukenmeGunu.Value > 7 &&
                    u.TahminiTukenmeGunu.Value <= 15);
                analiz.UyuyanUrunSayisi = analiz.UyuyanUrunler.Count;
                analiz.SiparisOnerisiSayisi = analiz.SiparisOnerileri.Count;
                analiz.ToplamOnerilenAdet = analiz.SiparisOnerileri.Sum(u => u.OnerilenSiparisAdedi);
                analiz.Son30GunToplamCikis = son30GunCikislar.Values.Sum();

                return View(analiz);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stok analizi oluşturulurken hata meydana geldi.");
                TempData["Hata"] = "Stok analizi oluşturulurken bir sorun oluştu.";
                return View("Index", new StokAnalizViewModel
                {
                    AnalizTarihi = DateTime.Now,
                    AnalizGunSayisi = 30
                });
            }
        }
    }
}
