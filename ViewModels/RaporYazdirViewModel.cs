namespace StokSiparisYonetim.Api.ViewModels
{
    public class RaporYazdirViewModel
    {
        public DateTime OlusturmaTarihi { get; set; }
        public int ToplamUrun { get; set; }
        public int ToplamStok { get; set; }
        public decimal StokDegeri { get; set; }
        public int ToplamSiparis { get; set; }
        public decimal ToplamSiparisTutari { get; set; }
        public List<RaporYazdirUrunViewModel> KritikUrunler { get; set; } = new();
        public List<RaporYazdirSiparisViewModel> SonSiparisler { get; set; } = new();
    }

    public class RaporYazdirUrunViewModel
    {
        public string UrunAdi { get; set; } = string.Empty;
        public int StokMiktari { get; set; }
        public decimal Fiyat { get; set; }
    }

    public class RaporYazdirSiparisViewModel
    {
        public int SiparisId { get; set; }
        public string MusteriAdi { get; set; } = string.Empty;
        public DateTime SiparisTarihi { get; set; }
        public string Durum { get; set; } = string.Empty;
        public decimal ToplamTutar { get; set; }
    }
}
