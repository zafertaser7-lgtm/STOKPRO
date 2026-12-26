using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporYazdirController : Controller
    {
        private readonly AppDbContext _context;

        public RaporYazdirController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var urunler = await _context.Urunler.AsNoTracking().ToListAsync();
            var siparisler = await _context.Siparisler.AsNoTracking()
                .Include(x => x.Musteri)
                .OrderByDescending(x => x.SiparisTarihi)
                .Take(20)
                .ToListAsync();

            var model = new RaporYazdirViewModel
            {
                OlusturmaTarihi = DateTime.Now,
                ToplamUrun = urunler.Count,
                ToplamStok = urunler.Sum(x => x.StokMiktari),
                StokDegeri = urunler.Sum(x => x.StokMiktari * x.Fiyat),
                ToplamSiparis = await _context.Siparisler.CountAsync(),
                ToplamSiparisTutari = await _context.Siparisler
                    .Where(x => x.Durum != "İptal Edildi")
                    .SumAsync(x => (decimal?)x.ToplamTutar) ?? 0m,
                KritikUrunler = urunler
                    .Where(x => x.StokMiktari <= 5)
                    .OrderBy(x => x.StokMiktari)
                    .Take(20)
                    .Select(x => new RaporYazdirUrunViewModel
                    {
                        UrunAdi = x.UrunAdi,
                        StokMiktari = x.StokMiktari,
                        Fiyat = x.Fiyat
                    }).ToList(),
                SonSiparisler = siparisler.Select(x => new RaporYazdirSiparisViewModel
                {
                    SiparisId = x.Id,
                    MusteriAdi = x.Musteri?.AdSoyad ?? "-",
                    SiparisTarihi = x.SiparisTarihi,
                    Durum = x.Durum,
                    ToplamTutar = x.ToplamTutar
                }).ToList()
            };

            return View(model);
        }
    }
}
