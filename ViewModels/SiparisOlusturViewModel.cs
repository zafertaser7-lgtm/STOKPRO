using System.ComponentModel.DataAnnotations;

namespace StokSiparisYonetim.Api.ViewModels
{
    public class SiparisOlusturViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen bir müşteri seçiniz.")]
        public int MusteriId { get; set; }

        [MinLength(1,
            ErrorMessage = "Siparişe en az bir ürün eklemelisiniz.")]
        public List<SiparisUrunSatiriViewModel> Urunler { get; set; }
            = new List<SiparisUrunSatiriViewModel>();
    }

    public class SiparisUrunSatiriViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen bir ürün seçiniz.")]
        public int UrunId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Ürün adedi en az 1 olmalıdır.")]
        public int Adet { get; set; }
    }
}