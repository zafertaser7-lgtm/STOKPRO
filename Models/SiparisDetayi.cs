
using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.Models
{
    public class SiparisDetayi
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SiparisId { get; set; }

        [Range(1, int.MaxValue)]
        public int UrunId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Ürün adedi en az 1 olmalıdır.")]
        public int Adet { get; set; }

        [Range(typeof(decimal), "0.01", "99999999999999.99",
            ErrorMessage = "Geçerli bir birim fiyat giriniz.")]
        public decimal BirimFiyat { get; set; }

        public Siparis Siparis { get; set; } = null!;

        public Urun Urun { get; set; } = null!;
    }
}
