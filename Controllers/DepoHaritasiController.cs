using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class DepoHaritasiController : Controller
    {
        private readonly AppDbContext _context;

        public DepoHaritasiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var raflar = await _context.Set<UrunDepoKonumu>()
                .AsNoTracking()
                .Include(x => x.Urun)
                .OrderBy(x => x.Bolum)
                .ThenBy(x => x.RafKodu)
                .Select(x => new DepoRafViewModel
                {
                    UrunId = x.UrunId,
                    UrunAdi = x.Urun != null ? x.Urun.UrunAdi : "Ürün bulunamadı",
                    Bolum = x.Bolum,
                    RafKodu = x.RafKodu,
                    Kapasite = x.Kapasite,
                    MevcutStok = x.Urun != null ? x.Urun.StokMiktari : 0
                })
                .ToListAsync();

            var urunler = await _context.Urunler
                .AsNoTracking()
                .OrderBy(x => x.UrunAdi)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.UrunAdi + " (#" + x.Id + ")"
                })
                .ToListAsync();

            return View(new DepoHaritasiViewModel
            {
                Raflar = raflar,
                UrunSecenekleri = urunler
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RafAta(DepoRafAtaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Hata"] = "Raf bilgileri geçerli değil.";
                return RedirectToAction(nameof(Index));
            }

            var urunVarMi = await _context.Urunler.AnyAsync(x => x.Id == model.UrunId);
            if (!urunVarMi)
                return NotFound();

            var kayit = await _context.Set<UrunDepoKonumu>()
                .FirstOrDefaultAsync(x => x.UrunId == model.UrunId);

            if (kayit == null)
            {
                kayit = new UrunDepoKonumu { UrunId = model.UrunId };
                _context.Add(kayit);
            }

            kayit.Bolum = model.Bolum.Trim().ToUpperInvariant();
            kayit.RafKodu = model.RafKodu.Trim().ToUpperInvariant();
            kayit.Kapasite = model.Kapasite;

            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Ürün raf konumu kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RafKaldir(int urunId)
        {
            var kayit = await _context.Set<UrunDepoKonumu>()
                .FirstOrDefaultAsync(x => x.UrunId == urunId);

            if (kayit != null)
            {
                _context.Remove(kayit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
