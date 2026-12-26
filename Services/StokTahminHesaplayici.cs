namespace StokSiparisYonetim.Api.Services
{
    public static class StokTahminHesaplayici
    {
        public static StokTahminSonucu Hesapla(
            int mevcutStok,
            int donemCikisi,
            int donemGunSayisi = 30,
            int hedefStokGunSayisi = 30)
        {
            if (mevcutStok < 0)
                throw new ArgumentOutOfRangeException(nameof(mevcutStok));
            if (donemCikisi < 0)
                throw new ArgumentOutOfRangeException(nameof(donemCikisi));
            if (donemGunSayisi <= 0)
                throw new ArgumentOutOfRangeException(nameof(donemGunSayisi));
            if (hedefStokGunSayisi <= 0)
                throw new ArgumentOutOfRangeException(nameof(hedefStokGunSayisi));

            if (donemCikisi == 0)
                return new StokTahminSonucu(null, null, 0, 0m);

            var gunlukOrtalama = donemCikisi / (decimal)donemGunSayisi;
            var tukenmeGunu = (int)Math.Ceiling(mevcutStok / gunlukOrtalama);
            var hedefStok = (int)Math.Ceiling(gunlukOrtalama * hedefStokGunSayisi);
            var pil = hedefStok <= 0
                ? 100
                : Math.Clamp((int)Math.Round(mevcutStok / (decimal)hedefStok * 100m), 0, 100);
            var onerilenAdet = Math.Max(0, hedefStok - mevcutStok);

            return new StokTahminSonucu(tukenmeGunu, pil, onerilenAdet, gunlukOrtalama);
        }
    }

    public record StokTahminSonucu(
        int? TahminiTukenmeGunu,
        int? StokPiliYuzdesi,
        int OnerilenSiparisAdedi,
        decimal GunlukOrtalamaCikis);
}
