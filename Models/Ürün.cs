
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class Urun
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100)]
        public string UrunAdi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Range(typeof(decimal), "0.01", "99999999999999.99",
            ErrorMessage = "Geçerli bir ürün fiyatı giriniz.",
            ParseLimitsInInvariantCulture = true)]
        public decimal Fiyat { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Stok miktarı negatif olamaz.")]
        public int StokMiktari { get; set; }

        public int? MarkaId { get; set; }

        public int? UrunModeliId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Geçerli bir kategori seçiniz.")]
        public int KategoriId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Geçerli bir tedarikçi seçiniz.")]
        public int TedarikciId { get; set; }

        [ValidateNever]
        public Marka? Marka { get; set; }

        [ValidateNever]
        public UrunModeli? UrunModeli { get; set; }

        [ValidateNever]
        public Kategori Kategori { get; set; } = null!;

        [ValidateNever]
        public Tedarikci Tedarikci { get; set; } = null!;

        [ValidateNever]
        public ICollection<SiparisDetayi> SiparisDetaylari { get; set; }
            = new List<SiparisDetayi>();
    }
}
