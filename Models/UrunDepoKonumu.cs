using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace StokSiparisYonetim.Api.Models
{
    // Her ürün için tek raf konumu tutar.
    [Index(nameof(UrunId), IsUnique = true)]
    public class UrunDepoKonumu
    {
        public int Id { get; set; }

        [Required]
        public int UrunId { get; set; }

        [Required(ErrorMessage = "Depo bölümü zorunludur.")]
        [StringLength(40)]
        public string Bolum { get; set; } = "A";

        [Required(ErrorMessage = "Raf kodu zorunludur.")]
        [StringLength(20)]
        public string RafKodu { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "Raf kapasitesi 1 ile 100000 arasında olmalıdır.")]
        public int Kapasite { get; set; } = 100;

        public Urun? Urun { get; set; }
    }
}