
using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.ViewModels
{
    public class StokHareketiOlusturViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir ürün seçiniz.")]
        public int UrunId { get; set; }

        [Required(ErrorMessage = "Hareket türünü seçiniz.")]
        public string HareketTuru { get; set; } = "Giriş";

        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        public int Miktar { get; set; } = 1;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Aciklama { get; set; }
    }
}
