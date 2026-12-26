
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class UrunYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public UrunYonetimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? arama)
        {
            var urunler = _context.Urunler
                .AsNoTracking()
                .Include(u => u.Kategori)
                .Include(u => u.Marka)
                .Include(u => u.Tedarikci)
                .Include(u => u.UrunModeli)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();

                urunler = urunler.Where(u =>
                    u.UrunAdi.Contains(arama) ||
                    u.Kategori.KategoriAdi.Contains(arama) ||
                    u.Tedarikci.FirmaAdi.Contains(arama) ||
                    (u.Marka != null && u.Marka.MarkaAdi.Contains(arama)) ||
                    (u.UrunModeli != null &&
                     u.UrunModeli.ModelAdi.Contains(arama)));
            }

            await SecimListeleriniHazirla();

            ViewBag.Arama = arama;

            var sonuc = await urunler
                .OrderBy(u => u.UrunAdi)
                .ToListAsync();

            return View(sonuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Urun urun)
        {
            await IliskileriDogrula(urun);

            if (!ModelState.IsValid)
                return DogrulamaHatalariDon();

            var yeniUrun = new Urun
            {
                UrunAdi = urun.UrunAdi.Trim(),
                Aciklama = urun.Aciklama?.Trim(),
                Fiyat = urun.Fiyat,
                StokMiktari = urun.StokMiktari,
                MarkaId = urun.MarkaId,
                UrunModeliId = urun.UrunModeliId,
                KategoriId = urun.KategoriId,
                TedarikciId = urun.TedarikciId
            };

            _context.Urunler.Add(yeniUrun);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, new
                {
                    basarili = false,
                    mesaj = "Ürün kaydedilirken veritabanı hatası oluştu."
                });
            }

            return Json(new { basarili = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Urun urun)
        {
            if (id != urun.Id)
            {
                return BadRequest(new
                {
                    basarili = false,
                    mesaj = "Ürün bilgileri geçersiz."
                });
            }

            var mevcutUrun = await _context.Urunler
                .FirstOrDefaultAsync(u => u.Id == id);

            if (mevcutUrun == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Düzenlenecek ürün bulunamadı."
                });
            }

            await IliskileriDogrula(urun);

            if (!ModelState.IsValid)
                return DogrulamaHatalariDon();

            mevcutUrun.UrunAdi = urun.UrunAdi.Trim();
            mevcutUrun.Aciklama = urun.Aciklama?.Trim();
            mevcutUrun.Fiyat = urun.Fiyat;
            mevcutUrun.StokMiktari = urun.StokMiktari;
            mevcutUrun.MarkaId = urun.MarkaId;
            mevcutUrun.UrunModeliId = urun.UrunModeliId;
            mevcutUrun.KategoriId = urun.KategoriId;
            mevcutUrun.TedarikciId = urun.TedarikciId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, new
                {
                    basarili = false,
                    mesaj = "Ürün güncellenirken veritabanı hatası oluştu."
                });
            }

            return Json(new { basarili = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var urun = await _context.Urunler
                .FirstOrDefaultAsync(u => u.Id == id);

            if (urun == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Silinecek ürün bulunamadı."
                });
            }

            bool siparisteKullanilmis = await _context.SiparisDetaylari
                .AnyAsync(sd => sd.UrunId == id);

            if (siparisteKullanilmis)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Bu ürün bir siparişte kullanıldığı için silinemez."
                });
            }

            _context.Urunler.Remove(urun);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Ürün silinemedi. İlişkili kayıtları kontrol ediniz."
                });
            }

            return Json(new { basarili = true });
        }

        [HttpGet]
        public async Task<IActionResult> MarkalariGetir(int kategoriId)
        {
            var markalar = await _context.Markalar
                .AsNoTracking()
                .OrderBy(m => m.MarkaAdi)
                .Select(m => new
                {
                    id = m.Id,
                    ad = m.MarkaAdi
                })
                .ToListAsync();

            return Json(markalar);
        }

        [HttpGet]
        public async Task<IActionResult> ModelleriGetir(
            int kategoriId,
            int markaId)
        {
            var modeller = await _context.UrunModelleri
                .AsNoTracking()
                .Where(m =>
                    m.KategoriId == kategoriId &&
                    m.MarkaId == markaId)
                .OrderBy(m => m.ModelAdi)
                .Select(m => new
                {
                    id = m.Id,
                    ad = m.ModelAdi
                })
                .ToListAsync();

            return Json(modeller);
        }

        private async Task IliskileriDogrula(Urun urun)
        {
            bool kategoriVar = await _context.Kategoriler
                .AnyAsync(k => k.Id == urun.KategoriId);

            if (!kategoriVar)
            {
                ModelState.AddModelError(
                    nameof(urun.KategoriId),
                    "Geçerli bir kategori seçiniz.");
            }

            bool tedarikciVar = await _context.Tedarikciler
                .AnyAsync(t => t.Id == urun.TedarikciId);

            if (!tedarikciVar)
            {
                ModelState.AddModelError(
                    nameof(urun.TedarikciId),
                    "Geçerli bir tedarikçi seçiniz.");
            }

            if (!urun.MarkaId.HasValue)
            {
                if (urun.UrunModeliId.HasValue)
                {
                    ModelState.AddModelError(
                        nameof(urun.MarkaId),
                        "Model seçmek için önce marka seçiniz.");
                }

                return;
            }

            var markaVar = await _context.Markalar
                .AnyAsync(m => m.Id == urun.MarkaId.Value);

            if (!markaVar)
            {
                ModelState.AddModelError(
                    nameof(urun.MarkaId),
                    "Seçilen marka bulunamadı.");

                return;
            }

            if (!urun.UrunModeliId.HasValue)
                return;

            var model = await _context.UrunModelleri
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.Id == urun.UrunModeliId.Value);

            if (model == null)
            {
                ModelState.AddModelError(
                    nameof(urun.UrunModeliId),
                    "Seçilen ürün modeli bulunamadı.");

                return;
            }

            if (model.KategoriId != urun.KategoriId ||
                model.MarkaId != urun.MarkaId.Value)
            {
                ModelState.AddModelError(
                    nameof(urun.UrunModeliId),
                    "Seçilen model, kategori veya markayla uyumlu değil.");
            }
        }

        private async Task SecimListeleriniHazirla()
        {
            var kategoriler = await _context.Kategoriler
                .AsNoTracking()
                .OrderBy(k => k.KategoriAdi)
                .ToListAsync();

            var tedarikciler = await _context.Tedarikciler
                .AsNoTracking()
                .OrderBy(t => t.FirmaAdi)
                .ToListAsync();

            var markalar = await _context.Markalar
                .AsNoTracking()
                .OrderBy(m => m.MarkaAdi)
                .ToListAsync();

            ViewBag.Kategoriler = new SelectList(
                kategoriler, "Id", "KategoriAdi");

            ViewBag.Tedarikciler = new SelectList(
                tedarikciler, "Id", "FirmaAdi");

            ViewBag.Markalar = new SelectList(
                markalar, "Id", "MarkaAdi");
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
                mesaj = "Lütfen formdaki hataları kontrol ediniz.",
                hatalar
            });
        }
    }
}
