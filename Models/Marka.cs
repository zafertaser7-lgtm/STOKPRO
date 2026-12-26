
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StokSiparisYonetim.Api.Models
{
    public class Marka
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka adı zorunludur.")]
        [StringLength(100)]
        public string MarkaAdi { get; set; } = string.Empty;

        [ValidateNever]
        public ICollection<Urun> Urunler { get; set; }
            = new List<Urun>();
    }
}
