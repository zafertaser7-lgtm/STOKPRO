
using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.Models
{
    public class Siparis
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Müşteri seçimi zorunludur.")]
        public int MusteriId { get; set; }

        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Range(typeof(decimal), "0", "99999999999999.99",
            ErrorMessage = "Geçerli bir sipariş tutarı giriniz.")]
        public decimal ToplamTutar { get; set; }

        [Required(ErrorMessage = "Sipariş durumu zorunludur.")]
        [StringLength(30)]
        public string Durum { get; set; } = "Beklemede";

        public Musteri Musteri { get; set; } = null!;

        public ICollection<SiparisDetayi> SiparisDetaylari { get; set; }
            = new List<SiparisDetayi>();
    }
}
