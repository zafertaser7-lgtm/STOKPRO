
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    public class TedarikciYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public TedarikciYonetimController(AppDbContext context)
        {
            _context = context;
        }

        // Tedarikçileri listeleme ve arama
        [HttpGet]
        public async Task<IActionResult> Index(string? arama)
        {
            var tedarikciler = _context.Tedarikciler
                .AsNoTracking()
                .Include(t => t.Urunler)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();

                tedarikciler = tedarikciler.Where(t =>
                    t.FirmaAdi.Contains(arama) ||
                    (t.Telefon != null && t.Telefon.Contains(arama)) ||
                    (t.Email != null && t.Email.Contains(arama)));
            }

            ViewBag.Arama = arama;

            var sonuc = await tedarikciler
                .OrderBy(t => t.FirmaAdi)
                .ToListAsync();

            return View(sonuc);
        }

        // Yeni tedarikçi kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tedarikci tedarikci)
        {
            TedarikciBilgileriniDuzenle(tedarikci);

            ModelState.Clear();
            TryValidateModel(tedarikci);

            if (!ModelState.IsValid)
            {
                return DogrulamaHatalariDon();
            }

            bool ayniFirmaVar = await _context.Tedarikciler
                .AnyAsync(t =>
                    t.FirmaAdi.ToLower() == tedarikci.FirmaAdi.ToLower());

            if (ayniFirmaVar)
            {
                ModelState.AddModelError(
                    nameof(tedarikci.FirmaAdi),
                    "Bu firma adına sahip bir tedarikçi zaten kayıtlı.");

                return DogrulamaHatalariDon();
            }

            var yeniTedarikci = new Tedarikci
            {
                FirmaAdi = tedarikci.FirmaAdi,
                Telefon = tedarikci.Telefon,
                Email = tedarikci.Email
            };

            _context.Tedarikciler.Add(yeniTedarikci);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Tedarikçi kaydedilemedi. Bilgileri kontrol edip tekrar deneyiniz."
                });
            }

            TempData["BasariMesaji"] =
                "Tedarikçi başarıyla eklendi.";

            return Json(new { basarili = true });
        }

        // Tedarikçi bilgilerini güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tedarikci tedarikci)
        {
            if (id != tedarikci.Id)
            {
                return BadRequest(new
                {
                    basarili = false,
                    mesaj = "Tedarikçi bilgileri geçersiz."
                });
            }

            var mevcutTedarikci = await _context.Tedarikciler
                .FirstOrDefaultAsync(t => t.Id == id);

            if (mevcutTedarikci == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Düzenlenecek tedarikçi bulunamadı."
                });
            }

            TedarikciBilgileriniDuzenle(tedarikci);

            ModelState.Clear();
            TryValidateModel(tedarikci);

            if (!ModelState.IsValid)
            {
                return DogrulamaHatalariDon();
            }

            bool ayniFirmaVar = await _context.Tedarikciler
                .AnyAsync(t =>
                    t.Id != id &&
                    t.FirmaAdi.ToLower() == tedarikci.FirmaAdi.ToLower());

            if (ayniFirmaVar)
            {
                ModelState.AddModelError(
                    nameof(tedarikci.FirmaAdi),
                    "Bu firma adı başka bir tedarikçide kullanılıyor.");

                return DogrulamaHatalariDon();
            }

            mevcutTedarikci.FirmaAdi = tedarikci.FirmaAdi;
            mevcutTedarikci.Telefon = tedarikci.Telefon;
            mevcutTedarikci.Email = tedarikci.Email;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Tedarikçi güncellenemedi. Bilgileri kontrol ediniz."
                });
            }

            TempData["BasariMesaji"] =
                "Tedarikçi bilgileri başarıyla güncellendi.";

            return Json(new { basarili = true });
        }

        // Tedarikçi silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var tedarikci = await _context.Tedarikciler
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tedarikci == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Silinecek tedarikçi bulunamadı."
                });
            }

            bool urunVar = await _context.Urunler
                .AnyAsync(u => u.TedarikciId == id);

            if (urunVar)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Bu tedarikçiye bağlı ürünler bulunduğu için silinemez."
                });
            }

            _context.Tedarikciler.Remove(tedarikci);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Tedarikçi silinemedi. İlişkili kayıtları kontrol ediniz."
                });
            }

            TempData["BasariMesaji"] =
                "Tedarikçi başarıyla silindi.";

            return Json(new { basarili = true });
        }

        // Formdan gelen metinleri temizleme
        private static void TedarikciBilgileriniDuzenle(
            Tedarikci tedarikci)
        {
            tedarikci.FirmaAdi =
                tedarikci.FirmaAdi?.Trim() ?? string.Empty;

            tedarikci.Telefon =
                string.IsNullOrWhiteSpace(tedarikci.Telefon)
                    ? null
                    : tedarikci.Telefon.Trim();

            tedarikci.Email =
                string.IsNullOrWhiteSpace(tedarikci.Email)
                    ? null
                    : tedarikci.Email.Trim();
        }

        // Model doğrulama hatalarını JSON olarak gönderme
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
                mesaj = "Lütfen tedarikçi bilgilerini kontrol ediniz.",
                hatalar
            });
        }
    }
}
