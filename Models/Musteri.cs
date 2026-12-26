
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class Musteri
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Müşteri adı zorunludur.")]
        [StringLength(100,
            ErrorMessage = "Müşteri adı en fazla 100 karakter olabilir.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [StringLength(20,
            ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        public string? Telefon { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(150,
            ErrorMessage = "E-posta adresi en fazla 150 karakter olabilir.")]
        public string? Email { get; set; }

        [StringLength(300,
            ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        public string? Adres { get; set; }

        [ValidateNever]
        public ICollection<Siparis> Siparisler { get; set; }
            = new List<Siparis>();
    }
}
