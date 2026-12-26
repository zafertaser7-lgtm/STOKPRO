
namespace StokSiparisYonetim.Api.ViewModels
{
    public class StokAnalizViewModel
    {
        public DateTime AnalizTarihi { get; set; }
        public int AnalizGunSayisi { get; set; }
        public int ToplamUrun { get; set; }

        public List<StokAnalizUrunViewModel> Urunler { get; set; } = new();

        public List<StokAnalizUrunViewModel> KritikUrunler { get; set; } = new();

        public List<StokAnalizUrunViewModel> UyuyanUrunler { get; set; } = new();

        public List<StokAnalizUrunViewModel> SiparisOnerileri { get; set; } = new();

        public int KritikUrunSayisi { get; set; }
        public int YaklasanTukenmeSayisi { get; set; }
        public int UyuyanUrunSayisi { get; set; }
        public int SiparisOnerisiSayisi { get; set; }
        public int ToplamOnerilenAdet { get; set; }
        public int Son30GunToplamCikis { get; set; }
    }

    public class StokAnalizUrunViewModel
    {
        public int UrunId { get; set; }
        public int? TedarikciId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int StokMiktari { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal StokDegeri => StokMiktari * BirimFiyat;
        public int Son30GunCikisAdedi { get; set; }
        public decimal GunlukOrtalamaCikis { get; set; }
        public int? TahminiTukenmeGunu { get; set; }
        public DateTime? SonCikisTarihi { get; set; }
        public string TedarikciAdi { get; set; } = "Tedarikçi belirtilmemiş";
        public int? StokPiliYuzdesi { get; set; }
        public int OnerilenSiparisAdedi { get; set; }
        public string Durum { get; set; } = "Normal";
        public string DurumCss { get; set; } = "normal";
    }
}
