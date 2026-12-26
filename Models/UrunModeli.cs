
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class UrunModeli
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Model adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Model adı en fazla 150 karakter olabilir.")]
        public string ModelAdi { get; set; } = string.Empty;

        [Required]
        public int MarkaId { get; set; }

        [Required]
        public int KategoriId { get; set; }

        [ValidateNever]
        public Marka Marka { get; set; } = null!;

        [ValidateNever]
        public Kategori Kategori { get; set; } = null!;

        [ValidateNever]
        public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
    }
}
