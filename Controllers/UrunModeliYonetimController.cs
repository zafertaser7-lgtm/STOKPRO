using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    public class UrunModeliYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public UrunModeliYonetimController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            await SecimListeleriniHazirla();

            var modeller = await _context.UrunModelleri
                .Include(m => m.Marka)
                .Include(m => m.Kategori)
                .OrderBy(m => m.Kategori.KategoriAdi)
                .ThenBy(m => m.Marka.MarkaAdi)
                .ThenBy(m => m.ModelAdi)
                .ToListAsync();

            return View(modeller);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet(
            [Bind("Id,ModelAdi,MarkaId,KategoriId")] UrunModeli model)
        {
            model.ModelAdi = model.ModelAdi?.Trim() ?? string.Empty;

            var kategoriVar = await _context.Kategoriler
                .AnyAsync(k => k.Id == model.KategoriId);

            var markaVar = await _context.Markalar
                .AnyAsync(m => m.Id == model.MarkaId);

            if (!kategoriVar)
                ModelState.AddModelError("KategoriId", "Geçerli bir kategori seçmelisiniz.");

            if (!markaVar)
                ModelState.AddModelError("MarkaId", "Geçerli bir marka seçmelisiniz.");

            var ayniModelVar = await _context.UrunModelleri.AnyAsync(m =>
                m.Id != model.Id &&
                m.KategoriId == model.KategoriId &&
                m.MarkaId == model.MarkaId &&
                m.ModelAdi == model.ModelAdi);

            if (ayniModelVar)
                ModelState.AddModelError("ModelAdi", "Bu marka ve kategori için aynı model zaten kayıtlı.");

            if (!ModelState.IsValid)
            {
                await SecimListeleriniHazirla();

                var liste = await ModelleriListele();
                return View("Index", liste);
            }

            if (model.Id == 0)
            {
                _context.UrunModelleri.Add(model);
                TempData["Basari"] = "Ürün modeli başarıyla eklendi.";
            }
            else
            {
                var mevcutModel = await _context.UrunModelleri
                    .FirstOrDefaultAsync(m => m.Id == model.Id);

                if (mevcutModel == null)
                    return NotFound();

                mevcutModel.ModelAdi = model.ModelAdi;
                mevcutModel.MarkaId = model.MarkaId;
                mevcutModel.KategoriId = model.KategoriId;

                TempData["Basari"] = "Ürün modeli başarıyla güncellendi.";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var model = await _context.UrunModelleri
                .Include(m => m.Urunler)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (model == null)
                return NotFound();

            if (model.Urunler.Any())
            {
                TempData["Hata"] = "Bu model ürünlerde kullanıldığı için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.UrunModelleri.Remove(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Ürün modeli silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<UrunModeli>> ModelleriListele()
        {
            return await _context.UrunModelleri
                .Include(m => m.Marka)
                .Include(m => m.Kategori)
                .OrderBy(m => m.Kategori.KategoriAdi)
                .ThenBy(m => m.Marka.MarkaAdi)
                .ThenBy(m => m.ModelAdi)
                .ToListAsync();
        }

        private async Task SecimListeleriniHazirla()
        {
            ViewBag.Kategoriler = await _context.Kategoriler
                .OrderBy(k => k.KategoriAdi)
                .ToListAsync();

            ViewBag.Markalar = await _context.Markalar
                .OrderBy(m => m.MarkaAdi)
                .ToListAsync();
        }
    }
}