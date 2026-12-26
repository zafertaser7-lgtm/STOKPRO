
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class Tedarikci
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Firma adı zorunludur.")]
        [StringLength(150,
            ErrorMessage = "Firma adı en fazla 150 karakter olabilir.")]
        public string FirmaAdi { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [StringLength(20,
            ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        public string? Telefon { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(150,
            ErrorMessage = "E-posta adresi en fazla 150 karakter olabilir.")]
        public string? Email { get; set; }

        [ValidateNever]
        public ICollection<Urun> Urunler { get; set; }
            = new List<Urun>();
    }
}
