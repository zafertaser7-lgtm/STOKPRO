
using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.ViewModels
{
    public class KullaniciYonetimViewModel
    {
        public List<KullaniciListeViewModel> Kullanicilar { get; set; } = new();

        public class KullaniciListeViewModel
        {
            public string Id { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Rol { get; set; } = "Personel";
            public bool AktifMi { get; set; }
        }
    }

    public class PersonelOlusturViewModel
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        public string Sifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol seçiniz.")]
        public string Rol { get; set; } = "Personel";
    }
}
