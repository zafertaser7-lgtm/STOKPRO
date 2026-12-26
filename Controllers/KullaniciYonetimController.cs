
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KullaniciYonetimController : Controller
    {
        private readonly UserManager<IdentityUser> _kullaniciYonetimi;
        private readonly RoleManager<IdentityRole> _rolYonetimi;

        public KullaniciYonetimController(
            UserManager<IdentityUser> kullaniciYonetimi,
            RoleManager<IdentityRole> rolYonetimi)
        {
            _kullaniciYonetimi = kullaniciYonetimi;
            _rolYonetimi = rolYonetimi;
        }

        public async Task<IActionResult> Index()
        {
            var kullanicilar = await _kullaniciYonetimi.Users
                .AsNoTracking()
                .OrderBy(x => x.Email)
                .ToListAsync();

            var model = new KullaniciYonetimViewModel();

            foreach (var kullanici in kullanicilar)
            {
                var roller = await _kullaniciYonetimi.GetRolesAsync(kullanici);

                model.Kullanicilar.Add(
                    new KullaniciYonetimViewModel.KullaniciListeViewModel
                    {
                        Id = kullanici.Id,
                        Email = kullanici.Email ?? kullanici.UserName ?? "-",
                        Rol = roller.FirstOrDefault() ?? "Rol Atanmamış",
                        AktifMi = !kullanici.LockoutEnd.HasValue ||
                                  kullanici.LockoutEnd.Value <= DateTimeOffset.UtcNow
                    });
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult PersonelOlustur()
        {
            return View(new PersonelOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PersonelOlustur(
            PersonelOlusturViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Rol != "Admin" && model.Rol != "Personel")
            {
                ModelState.AddModelError(nameof(model.Rol), "Geçersiz rol.");
                return View(model);
            }

            if (!await _rolYonetimi.RoleExistsAsync(model.Rol))
            {
                ModelState.AddModelError(string.Empty,
                    "Seçilen rol sistemde bulunamadı.");
                return View(model);
            }

            var kullanici = new IdentityUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = false
            };

            var sonuc = await _kullaniciYonetimi.CreateAsync(
                kullanici, model.Sifre);

            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                    ModelState.AddModelError(string.Empty, hata.Description);

                return View(model);
            }

            var rolSonucu = await _kullaniciYonetimi.AddToRoleAsync(
                kullanici, model.Rol);

            if (!rolSonucu.Succeeded)
            {
                await _kullaniciYonetimi.DeleteAsync(kullanici);

                foreach (var hata in rolSonucu.Errors)
                    ModelState.AddModelError(string.Empty, hata.Description);

                return View(model);
            }

            TempData["Basari"] = "Kullanıcı başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(
            string kullaniciId, string yeniRol)
        {
            if (yeniRol != "Admin" && yeniRol != "Personel")
            {
                TempData["Hata"] = "Geçersiz rol seçimi.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _rolYonetimi.RoleExistsAsync(yeniRol))
            {
                TempData["Hata"] = "Seçilen rol sistemde bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var kullanici = await _kullaniciYonetimi.FindByIdAsync(kullaniciId);

            if (kullanici == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var mevcutRoller = await _kullaniciYonetimi.GetRolesAsync(kullanici);

            if (mevcutRoller.Contains("Admin") &&
                yeniRol != "Admin")
            {
                if (kullanici.Id == _kullaniciYonetimi.GetUserId(User))
                {
                    TempData["Hata"] =
                        "Kendi yönetici yetkinizi kaldıramazsınız.";
                    return RedirectToAction(nameof(Index));
                }

                var adminSayisi = await _kullaniciYonetimi
                    .GetUsersInRoleAsync("Admin");

                if (adminSayisi.Count <= 1)
                {
                    TempData["Hata"] =
                        "Sistemdeki son Admin'in rolü değiştirilemez.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (mevcutRoller.Contains(yeniRol))
            {
                TempData["Hata"] = "Kullanıcı zaten bu role sahip.";
                return RedirectToAction(nameof(Index));
            }

            var silmeSonucu = await _kullaniciYonetimi
                .RemoveFromRolesAsync(kullanici, mevcutRoller);

            if (!silmeSonucu.Succeeded)
            {
                TempData["Hata"] = "Mevcut rol kaldırılamadı.";
                return RedirectToAction(nameof(Index));
            }

            var eklemeSonucu = await _kullaniciYonetimi
                .AddToRoleAsync(kullanici, yeniRol);

            if (!eklemeSonucu.Succeeded)
            {
                if (mevcutRoller.Any())
                    await _kullaniciYonetimi.AddToRolesAsync(
                        kullanici, mevcutRoller);

                TempData["Hata"] = "Yeni rol atanamadı.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Basari"] =
                "Kullanıcı rolü güncellendi. Değişikliğin oturuma yansıması için kullanıcının yeniden giriş yapması gerekir.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(string kullaniciId)
        {
            var kullanici = await _kullaniciYonetimi.FindByIdAsync(kullaniciId);

            if (kullanici == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (kullanici.Id == _kullaniciYonetimi.GetUserId(User))
            {
                TempData["Hata"] =
                    "Kendi hesabınızın durumunu değiştiremezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            var roller = await _kullaniciYonetimi.GetRolesAsync(kullanici);

            var aktifMi = !kullanici.LockoutEnd.HasValue ||
                          kullanici.LockoutEnd.Value <= DateTimeOffset.UtcNow;

            if (aktifMi && roller.Contains("Admin"))
            {
                var adminler = await _kullaniciYonetimi
                    .GetUsersInRoleAsync("Admin");

                var aktifAdminSayisi = 0;

                foreach (var admin in adminler)
                {
                    if (!admin.LockoutEnd.HasValue ||
                        admin.LockoutEnd.Value <= DateTimeOffset.UtcNow)
                    {
                        aktifAdminSayisi++;
                    }
                }

                if (aktifAdminSayisi <= 1)
                {
                    TempData["Hata"] =
                        "Sistemdeki son aktif Admin devre dışı bırakılamaz.";
                    return RedirectToAction(nameof(Index));
                }
            }

            await _kullaniciYonetimi.SetLockoutEnabledAsync(kullanici, true);

            var sonuc = await _kullaniciYonetimi.SetLockoutEndDateAsync(
                kullanici,
                aktifMi
                    ? DateTimeOffset.UtcNow.AddYears(100)
                    : null);

            TempData[sonuc.Succeeded ? "Basari" : "Hata"] =
                sonuc.Succeeded
                    ? (aktifMi ? "Kullanıcı devre dışı bırakıldı." :
                                 "Kullanıcı yeniden aktifleştirildi.")
                    : "Kullanıcı durumu değiştirilemedi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
