using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class SiparisYolculuguController : Controller
    {
        private readonly AppDbContext _context;

        public SiparisYolculuguController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var siparis = await _context.Siparisler
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new SiparisYolculuguViewModel
                {
                    SiparisId = x.Id,
                    MusteriAdi = x.Musteri != null ? x.Musteri.AdSoyad : "Müşteri bilgisi bulunamadı",
                    SiparisTarihi = x.SiparisTarihi,
                    Durum = x.Durum,
                    ToplamTutar = x.ToplamTutar
                })
                .FirstOrDefaultAsync();

            if (siparis == null)
                return NotFound();

            return View(siparis);
        }
    }
}
