using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class UrunZamanTuneliController : Controller
    {
        private readonly AppDbContext _context;

        public UrunZamanTuneliController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var urun = await _context.Urunler
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new { x.Id, x.UrunAdi, x.StokMiktari })
                .FirstOrDefaultAsync();

            if (urun == null)
                return NotFound();

            var hareketler = await _context.StokHareketleri
                .AsNoTracking()
                .Where(x => x.UrunId == id)
                .OrderByDescending(x => x.IslemTarihi)
                .Take(100)
                .Select(x => new UrunZamanTuneliHareketViewModel
                {
                    HareketTuru = x.HareketTuru,
                    Miktar = x.Miktar,
                    OncekiStok = x.OncekiStok,
                    SonrakiStok = x.SonrakiStok,
                    IslemNedeni = x.IslemNedeni,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    SiparisId = x.SiparisId
                })
                .ToListAsync();

            var model = new UrunZamanTuneliViewModel
            {
                UrunId = urun.Id,
                UrunAdi = urun.UrunAdi,
                MevcutStok = urun.StokMiktari,
                Hareketler = hareketler
            };

            return View(model);
        }
    }
}
