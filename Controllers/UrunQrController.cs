using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class UrunQrController : Controller
    {
        private readonly AppDbContext _context;

        public UrunQrController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var urun = await _context.Urunler
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new UrunQrViewModel
                {
                    UrunId = x.Id,
                    UrunAdi = x.UrunAdi,
                    StokMiktari = x.StokMiktari
                })
                .FirstOrDefaultAsync();

            if (urun == null)
                return NotFound();

            urun.QrIcerigi = Url.Action(
                "Index",
                "UrunZamanTuneli",
                new { id = urun.UrunId },
                Request.Scheme
            ) ?? string.Empty;

            return View(urun);
        }
    }
}
