namespace StokSiparisYonetim.Api.ViewModels
{
    public class RaporlamaViewModel
    {
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }

        public int ToplamSiparis { get; set; }
        public int IptalSiparis { get; set; }
        public int TamamlananSiparis { get; set; }
        public decimal ToplamSatis { get; set; }
        public decimal OrtalamaSiparisTutari { get; set; }

        public int ToplamStokGirisi { get; set; }
        public int ToplamStokCikisi { get; set; }

        public List<EnCokSatilanUrunViewModel> EnCokSatilanUrunler { get; set; } = new();
        public List<StokHareketOzetViewModel> StokHareketOzetleri { get; set; } = new();
    }

    public class EnCokSatilanUrunViewModel
    {
        public string UrunAdi { get; set; } = string.Empty;
        public int ToplamAdet { get; set; }
        public decimal ToplamTutar { get; set; }
    }

    public class StokHareketOzetViewModel
    {
        public string HareketTuru { get; set; } = string.Empty;
        public int ToplamAdet { get; set; }
        public int IslemSayisi { get; set; }
    }
}