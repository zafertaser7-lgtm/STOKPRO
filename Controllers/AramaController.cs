using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class AramaController : Controller
    {
        private readonly AppDbContext _context;

        public AramaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Ara(string? terim)
        {
            if (string.IsNullOrWhiteSpace(terim))
                return Json(Array.Empty<object>());

            terim = terim.Trim();
            if (terim.Length > 80)
                terim = terim[..80];

            var sonuc = new List<object>();

            var urunler = await _context.Urunler
                .AsNoTracking()
                .Where(x => x.UrunAdi.Contains(terim))
                .OrderBy(x => x.UrunAdi)
                .Take(5)
                .Select(x => new { x.Id, x.UrunAdi, x.StokMiktari })
                .ToListAsync();

            sonuc.AddRange(urunler.Select(x => new
            {
                tur = "Ürün",
                baslik = x.UrunAdi,
                aciklama = $"Ürün no: #{x.Id} · Stok: {x.StokMiktari}",
                url = Url.Action("Index", "UrunZamanTuneli", new { id = x.Id })
            }));

            var musteriler = await _context.Musteriler
                .AsNoTracking()
                .Where(x => x.AdSoyad.Contains(terim))
                .OrderBy(x => x.AdSoyad)
                .Take(5)
                .Select(x => new { x.Id, x.AdSoyad })
                .ToListAsync();

            sonuc.AddRange(musteriler.Select(x => new
            {
                tur = "Müşteri",
                baslik = x.AdSoyad,
                aciklama = $"Müşteri no: #{x.Id}",
                url = Url.Action("Index", "MusteriYonetim")
            }));

            var tedarikciler = await _context.Tedarikciler
                .AsNoTracking()
                .Where(x => x.FirmaAdi.Contains(terim))
                .OrderBy(x => x.FirmaAdi)
                .Take(5)
                .Select(x => new { x.Id, x.FirmaAdi })
                .ToListAsync();

            sonuc.AddRange(tedarikciler.Select(x => new
            {
                tur = "Tedarikçi",
                baslik = x.FirmaAdi,
                aciklama = $"Tedarikçi no: #{x.Id}",
                url = Url.Action("Index", "TedarikciYonetim")
            }));

            var siparisler = await _context.Siparisler
                .AsNoTracking()
                .Where(x => x.Musteri != null && x.Musteri.AdSoyad.Contains(terim))
                .OrderByDescending(x => x.SiparisTarihi)
                .Take(5)
                .Select(x => new
                {
                    x.Id,
                    x.Durum,
                    x.SiparisTarihi,
                    MusteriAdi = x.Musteri!.AdSoyad
                })
                .ToListAsync();

            sonuc.AddRange(siparisler.Select(x => new
            {
                tur = "Sipariş",
                baslik = $"#{x.Id} · {x.MusteriAdi}",
                aciklama = $"{x.Durum} · {x.SiparisTarihi:dd.MM.yyyy}",
                url = Url.Action("Index", "SiparisYolculugu", new { id = x.Id })
            }));

            return Json(sonuc.Take(20));
        }
    }
}
