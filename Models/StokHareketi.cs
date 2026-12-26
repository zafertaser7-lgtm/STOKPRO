
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class StokHareketi
    {
        public int Id { get; set; }

        [Required]
        public int UrunId { get; set; }

        // Giriş veya Çıkış
        [Required]
        [StringLength(20)]
        public string HareketTuru { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Miktar { get; set; }

        // İşlem öncesindeki stok miktarı
        [Range(0, int.MaxValue)]
        public int OncekiStok { get; set; }

        // İşlem sonrasındaki stok miktarı
        [Range(0, int.MaxValue)]
        public int SonrakiStok { get; set; }

        // Manuel giriş, sipariş oluşturma, sipariş iptali vb.
        [Required]
        [StringLength(100)]
        public string IslemNedeni { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public DateTime IslemTarihi { get; set; } = DateTime.Now;

        // Hareket bir siparişten kaynaklanıyorsa ilişkilendirilecek.
        public int? SiparisId { get; set; }

        [ValidateNever]
        public Urun? Urun { get; set; }

        [ValidateNever]
        public Siparis? Siparis { get; set; }
    }
}
