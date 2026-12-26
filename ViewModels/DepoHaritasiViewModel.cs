using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.ViewModels
{
    public class DepoHaritasiViewModel
    {
        public List<DepoRafViewModel> Raflar { get; set; } = new();
        public List<SelectListItem> UrunSecenekleri { get; set; } = new();
    }

    public class DepoRafViewModel
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public string Bolum { get; set; } = string.Empty;
        public string RafKodu { get; set; } = string.Empty;
        public int Kapasite { get; set; }
        public int MevcutStok { get; set; }
        public int DolulukYuzdesi => Kapasite <= 0 ? 0 : Math.Clamp((int)Math.Round(MevcutStok / (decimal)Kapasite * 100m), 0, 100);
        public string Durum => MevcutStok <= 0 ? "bos" : DolulukYuzdesi <= 20 ? "dusuk" : "normal";
    }

    public class DepoRafAtaViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Ürün seçmelisiniz.")]
        public int UrunId { get; set; }

        [Required, StringLength(40)]
        public string Bolum { get; set; } = "A";

        [Required, StringLength(20)]
        public string RafKodu { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "Kapasite 1 ile 100000 arasında olmalıdır.")]
        public int Kapasite { get; set; } = 100;
    }
}
