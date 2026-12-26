
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    public class MusteriYonetimController : Controller
    {
        private readonly AppDbContext _context;

        public MusteriYonetimController(AppDbContext context)
        {
            _context = context;
        }

        // Müşterileri listeleme ve arama
        [HttpGet]
        public async Task<IActionResult> Index(string? arama)
        {
            var musteriler = _context.Musteriler
                .AsNoTracking()
                .Include(m => m.Siparisler)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();

                musteriler = musteriler.Where(m =>
                    m.AdSoyad.Contains(arama) ||
                    (m.Telefon != null && m.Telefon.Contains(arama)) ||
                    (m.Email != null && m.Email.Contains(arama)));
            }

            ViewBag.Arama = arama;

            var sonuc = await musteriler
                .OrderBy(m => m.AdSoyad)
                .ToListAsync();

            return View(sonuc);
        }

        // Yeni müşteri kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Musteri musteri)
        {
            MusteriBilgileriniDuzenle(musteri);

            ModelState.Clear();
            TryValidateModel(musteri);

            if (!ModelState.IsValid)
            {
                return DogrulamaHatalariDon();
            }

            if (!string.IsNullOrWhiteSpace(musteri.Email))
            {
                bool emailVar = await _context.Musteriler
                    .AnyAsync(m =>
                        m.Email != null &&
                        m.Email.ToLower() == musteri.Email.ToLower());

                if (emailVar)
                {
                    ModelState.AddModelError(
                        nameof(musteri.Email),
                        "Bu e-posta adresi başka bir müşteride kayıtlı.");

                    return DogrulamaHatalariDon();
                }
            }

            var yeniMusteri = new Musteri
            {
                AdSoyad = musteri.AdSoyad,
                Telefon = musteri.Telefon,
                Email = musteri.Email,
                Adres = musteri.Adres
            };

            _context.Musteriler.Add(yeniMusteri);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Müşteri kaydedilemedi. Bilgileri kontrol edip tekrar deneyiniz."
                });
            }

            TempData["BasariMesaji"] = "Müşteri başarıyla eklendi.";

            return Json(new { basarili = true });
        }

        // Müşteri bilgilerini güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Musteri musteri)
        {
            if (id != musteri.Id)
            {
                return BadRequest(new
                {
                    basarili = false,
                    mesaj = "Müşteri bilgileri geçersiz."
                });
            }

            var mevcutMusteri = await _context.Musteriler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mevcutMusteri == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Düzenlenecek müşteri bulunamadı."
                });
            }

            MusteriBilgileriniDuzenle(musteri);

            ModelState.Clear();
            TryValidateModel(musteri);

            if (!ModelState.IsValid)
            {
                return DogrulamaHatalariDon();
            }

            if (!string.IsNullOrWhiteSpace(musteri.Email))
            {
                bool emailVar = await _context.Musteriler
                    .AnyAsync(m =>
                        m.Id != id &&
                        m.Email != null &&
                        m.Email.ToLower() == musteri.Email.ToLower());

                if (emailVar)
                {
                    ModelState.AddModelError(
                        nameof(musteri.Email),
                        "Bu e-posta adresi başka bir müşteride kayıtlı.");

                    return DogrulamaHatalariDon();
                }
            }

            mevcutMusteri.AdSoyad = musteri.AdSoyad;
            mevcutMusteri.Telefon = musteri.Telefon;
            mevcutMusteri.Email = musteri.Email;
            mevcutMusteri.Adres = musteri.Adres;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Müşteri güncellenemedi. Bilgileri kontrol ediniz."
                });
            }

            TempData["BasariMesaji"] =
                "Müşteri bilgileri başarıyla güncellendi.";

            return Json(new { basarili = true });
        }

        // Müşteri silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var musteri = await _context.Musteriler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (musteri == null)
            {
                return NotFound(new
                {
                    basarili = false,
                    mesaj = "Silinecek müşteri bulunamadı."
                });
            }

            bool siparisVar = await _context.Siparisler
                .AnyAsync(s => s.MusteriId == id);

            if (siparisVar)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Bu müşteriye ait siparişler bulunduğu için müşteri silinemez."
                });
            }

            _context.Musteriler.Remove(musteri);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    basarili = false,
                    mesaj = "Müşteri silinemedi. İlişkili kayıtları kontrol ediniz."
                });
            }

            TempData["BasariMesaji"] = "Müşteri başarıyla silindi.";

            return Json(new { basarili = true });
        }

        // Müşteri bilgilerini temizleme
        private static void MusteriBilgileriniDuzenle(Musteri musteri)
        {
            musteri.AdSoyad =
                musteri.AdSoyad?.Trim() ?? string.Empty;

            musteri.Telefon =
                string.IsNullOrWhiteSpace(musteri.Telefon)
                    ? null
                    : musteri.Telefon.Trim();

            musteri.Email =
                string.IsNullOrWhiteSpace(musteri.Email)
                    ? null
                    : musteri.Email.Trim();

            musteri.Adres =
                string.IsNullOrWhiteSpace(musteri.Adres)
                    ? null
                    : musteri.Adres.Trim();
        }

        // Form doğrulama hatalarını JSON olarak gönderme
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
                mesaj = "Lütfen müşteri bilgilerini kontrol ediniz.",
                hatalar
            });
        }
    }
}
