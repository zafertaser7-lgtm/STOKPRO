namespace StokSiparisYonetim.Api.ViewModels
{
    public class AnaSayfaViewModel
    {
        public int ToplamUrun { get; set; }
        public int ToplamMusteri { get; set; }
        public int ToplamSiparis { get; set; }
        public int ToplamStok { get; set; }

        public decimal ToplamStokDegeri { get; set; }

        public int KritikStokSayisi { get; set; }
        public int BekleyenSiparis { get; set; }
        public int HazirlananSiparis { get; set; }
        public int TamamlananSiparis { get; set; }

        public List<SonSiparisViewModel> SonSiparisler { get; set; } = new();
        public List<KritikStokViewModel> KritikStokUrunleri { get; set; } = new();
        public List<SonStokHareketiViewModel> SonStokHareketleri { get; set; } = new();
    }

    public class SonSiparisViewModel
    {
        public int SiparisId { get; set; }
        public string MusteriAdi { get; set; } = string.Empty;
        public DateTime SiparisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    public class KritikStokViewModel
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int StokMiktari { get; set; }
    }

    public class SonStokHareketiViewModel
    {
        public string UrunAdi { get; set; } = string.Empty;
        public string HareketTuru { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string IslemNedeni { get; set; } = string.Empty;
        public int? SiparisId { get; set; }
    }
}