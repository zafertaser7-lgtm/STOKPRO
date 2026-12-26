namespace StokSiparisYonetim.Api.ViewModels
{
    public class UrunZamanTuneliViewModel
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int MevcutStok { get; set; }
        public List<UrunZamanTuneliHareketViewModel> Hareketler { get; set; } = new();
    }

    public class UrunZamanTuneliHareketViewModel
    {
        public string HareketTuru { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public int OncekiStok { get; set; }
        public int SonrakiStok { get; set; }
        public string IslemNedeni { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public DateTime IslemTarihi { get; set; }
        public int? SiparisId { get; set; }
    }
}
