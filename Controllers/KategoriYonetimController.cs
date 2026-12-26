
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KategoriYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public KategoriYonetimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? arama)
        {
            var kategoriler = _context.Kategoriler
                .AsNoTracking()
                .Include(k => k.Urunler)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();

                kategoriler = kategoriler.Where(k =>
                    k.KategoriAdi.Contains(arama));
            }

            ViewBag.Arama = arama;

            var sonuc = await kategoriler
                .OrderBy(k => k.KategoriAdi)
                .ToListAsync();

            return View(sonuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori kategori)
        {
            kategori.KategoriAdi = kategori.KategoriAdi?.Trim()
                ?? string.Empty;

            if (!ModelState.IsValid)
                return DogrulamaHatalariDon();

            bool ayniAdVar = await _context.Kategoriler
                .AnyAsync(k => k.KategoriAdi == kategori.KategoriAdi);

            if (ayniAdVar)
            {
                ModelState.AddModelError(
                    nameof(kategori.KategoriAdi),
                    "Bu kategori adı zaten kullanılıyor.");

                return DogrulamaHatalariDon();
            }

            var yeniKategori = new Kategori
            {
                KategoriAdi = kategori.KategoriAdi
            };

            _context.Kategoriler.Add(yeniKategori);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Kategori kaydedilemedi. Kategori adının daha önce kullanılmadığından emin olun."
                });
            }

            TempData["BasariMesaji"] = "Kategori başarıyla eklendi.";

            return Json(new { basarili = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategori kategori)
        {
            if (id != kategori.Id)
            {
                return BadRequest(new
                {
                    basarili = false,
                    mesaj = "Kategori bilgileri geçersiz."
                });
            }

            var mevcutKategori = await _context.Kategoriler
                .FirstOrDefaultAsync(k => k.Id == id);

            if (mevcutKategori == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Düzenlenecek kategori bulunamadı."
                });
            }

            kategori.KategoriAdi = kategori.KategoriAdi?.Trim()
                ?? string.Empty;

            if (!ModelState.IsValid)
                return DogrulamaHatalariDon();

            bool ayniAdVar = await _context.Kategoriler
                .AnyAsync(k =>
                    k.Id != id &&
                    k.KategoriAdi == kategori.KategoriAdi);

            if (ayniAdVar)
            {
                ModelState.AddModelError(
                    nameof(kategori.KategoriAdi),
                    "Bu kategori adı başka bir kayıtta kullanılıyor.");

                return DogrulamaHatalariDon();
            }

            mevcutKategori.KategoriAdi = kategori.KategoriAdi;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Kategori güncellenemedi. Kategori adını kontrol edin."
                });
            }

            TempData["BasariMesaji"] = "Kategori başarıyla güncellendi.";

            return Json(new { basarili = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _context.Kategoriler
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kategori == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Silinecek kategori bulunamadı."
                });
            }

            bool urunVar = await _context.Urunler
                .AnyAsync(u => u.KategoriId == id);

            if (urunVar)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Bu kategoriye bağlı ürünler bulunduğu için silinemez."
                });
            }

            _context.Kategoriler.Remove(kategori);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Kategori silinemedi. İlişkili kayıtları kontrol edin."
                });
            }

            TempData["BasariMesaji"] = "Kategori başarıyla silindi.";

            return Json(new { basarili = true });
        }

        private IActionResult DogrulamaHatalariDon()
        {
            var hatalar = ModelState
                .Where(x => x.Value != null &&
                            x.Value.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(h =>
                            string.IsNullOrWhiteSpace(h.ErrorMessage)
                                ? "Geçerli bir değer giriniz."
                                : h.ErrorMessage)
                        .ToArray());

            return BadRequest(new
            {
                basarili = false,
                mesaj = "Lütfen kategori bilgilerini kontrol edin.",
                hatalar
            });
        }
    }
}
