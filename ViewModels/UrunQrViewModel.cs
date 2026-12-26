namespace StokSiparisYonetim.Api.ViewModels
{
    public class UrunQrViewModel
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int StokMiktari { get; set; }
        public string QrIcerigi { get; set; } = string.Empty;
    }
}
