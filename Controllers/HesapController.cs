
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StokSiparisYonetim.Api.ViewModels;

namespace StokSiparisYonetim.Api.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<IdentityUser> _kullaniciYonetimi;
        private readonly SignInManager<IdentityUser> _girisYonetimi;

        public HesapController(
            UserManager<IdentityUser> kullaniciYonetimi,
            SignInManager<IdentityUser> girisYonetimi)
        {
            _kullaniciYonetimi = kullaniciYonetimi;
            _girisYonetimi = girisYonetimi;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Giris(string? returnUrl = null)
        {
            return View(new GirisViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var sonuc = await _girisYonetimi.PasswordSignInAsync(
                model.Email,
                model.Sifre,
                model.BeniHatirla,
                lockoutOnFailure: true);

            if (sonuc.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) &&
                    Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(
                string.Empty,
                "E-posta adresi veya şifre hatalı.");

            return View(model);
        }

        // Yeni hesapları yalnızca Admin oluşturabilir.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var kullanici = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var sonuc = await _kullaniciYonetimi.CreateAsync(
                kullanici,
                model.Sifre);

            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                    ModelState.AddModelError(string.Empty, hata.Description);

                return View(model);
            }

            var rolSonucu = await _kullaniciYonetimi.AddToRoleAsync(
                kullanici,
                "Personel");

            if (!rolSonucu.Succeeded)
            {
                await _kullaniciYonetimi.DeleteAsync(kullanici);

                foreach (var hata in rolSonucu.Errors)
                    ModelState.AddModelError(string.Empty, hata.Description);

                return View(model);
            }

            return RedirectToAction("Index", "KullaniciYonetim");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _girisYonetimi.SignOutAsync();

            return RedirectToAction(nameof(Giris));
        }
    }
}
