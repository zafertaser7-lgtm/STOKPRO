using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace StokSiparisYonetim.Api.Controllers
{
    [AllowAnonymous]
    [Route("Hata")]
    public class HataController : Controller
    {
        private readonly ILogger<HataController> _logger;
        private readonly IWebHostEnvironment _environment;

        public HataController(
            ILogger<HataController> logger,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        [Route("Genel")]
        public IActionResult Genel()
        {
            var hata = HttpContext.Features
                .Get<IExceptionHandlerPathFeature>();

            if (hata?.Error != null)
            {
                _logger.LogError(
                    hata.Error,
                    "Beklenmeyen uygulama hatası. İstek yolu: {IstekYolu}",
                    hata.Path
                );
            }

            Response.StatusCode = StatusCodes.Status500InternalServerError;

            if (AjaxIstekMi())
            {
                return StatusCode(500, new
                {
                    basarili = false,
                    mesaj = "Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin."
                });
            }

            SayfaBilgisiHazirla(
                500,
                "Bir hata oluştu",
                "İşleminiz sırasında beklenmeyen bir sorun oluştu. Lütfen tekrar deneyin."
            );

            if (_environment.IsDevelopment() && hata?.Error != null)
            {
                ViewBag.GelistirmeDetayi = hata.Error.ToString();
            }

            return View("Index");
        }

        [Route("ErisimYasak")]
        public IActionResult ErisimYasak()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;

            SayfaBilgisiHazirla(
                403,
                "Erişim izniniz bulunmuyor",
                "Bu sayfaya erişmek için gerekli yetkiye sahip değilsiniz."
            );

            return View("Index");
        }

        [Route("Durum")]
        public IActionResult Durum(int kod)
        {
            var sayfa = kod switch
            {
                404 => (
                    "Sayfa bulunamadı",
                    "Aradığınız sayfa bulunamadı veya kaldırılmış olabilir."
                ),

                403 => (
                    "Erişim izniniz bulunmuyor",
                    "Bu işlem için gerekli yetkiye sahip değilsiniz."
                ),

                401 => (
                    "Oturum gerekli",
                    "Bu sayfayı görüntülemek için giriş yapmanız gerekiyor."
                ),

                _ => (
                    "Bir sorun oluştu",
                    "İsteğiniz işlenirken bir sorun meydana geldi."
                )
            };

            int durumKodu = kod is >= 400 and <= 599 ? kod : 500;

            Response.StatusCode = durumKodu;

            SayfaBilgisiHazirla(
                durumKodu,
                sayfa.Item1,
                sayfa.Item2
            );

            return View("Index");
        }

        private void SayfaBilgisiHazirla(
            int kod,
            string baslik,
            string aciklama)
        {
            ViewBag.Kod = kod;
            ViewBag.Baslik = baslik;
            ViewBag.Aciklama = aciklama;
        }

        private bool AjaxIstekMi()
        {
            return string.Equals(
                       Request.Headers["X-Requested-With"],
                       "XMLHttpRequest",
                       StringComparison.OrdinalIgnoreCase
                   )
                   ||
                   Request.Headers.Accept.Any(x =>
                       x?.Contains(
                           "application/json",
                           StringComparison.OrdinalIgnoreCase
                       ) == true
                   );
        }
    }
}