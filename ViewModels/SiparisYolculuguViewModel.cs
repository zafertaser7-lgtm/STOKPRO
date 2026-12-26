namespace StokSiparisYonetim.Api.ViewModels
{
    public class SiparisYolculuguViewModel
    {
        public int SiparisId { get; set; }
        public string MusteriAdi { get; set; } = string.Empty;
        public DateTime SiparisTarihi { get; set; }
        public string Durum { get; set; } = string.Empty;
        public decimal ToplamTutar { get; set; }
    }
}
