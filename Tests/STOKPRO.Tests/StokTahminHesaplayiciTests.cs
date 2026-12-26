using StokSiparisYonetim.Api.Services;
using Xunit;

namespace STOKPRO.Tests
{
    public class StokTahminHesaplayiciTests
    {
        [Fact]
        public void OtuzGunlukCikisYoksaTahminUretmez()
        {
            var sonuc = StokTahminHesaplayici.Hesapla(25, 0);

            Assert.Null(sonuc.TahminiTukenmeGunu);
            Assert.Null(sonuc.StokPiliYuzdesi);
            Assert.Equal(0, sonuc.OnerilenSiparisAdedi);
        }

        [Fact]
        public void StokTukenmeGunuOrtalamaTuketimdenHesaplanir()
        {
            var sonuc = StokTahminHesaplayici.Hesapla(20, 30);

            Assert.Equal((int?)20, sonuc.TahminiTukenmeGunu);
            Assert.Equal(10, sonuc.OnerilenSiparisAdedi);
            Assert.Equal(30m, sonuc.GunlukOrtalamaCikis * 30m);
        }

        [Fact]
        public void StokHedefinUzerindeyseSiparisOnermez()
        {
            var sonuc = StokTahminHesaplayici.Hesapla(150, 30);

            Assert.Equal(0, sonuc.OnerilenSiparisAdedi);
            Assert.Equal((int?)100, sonuc.StokPiliYuzdesi);
        }

        [Theory]
        [InlineData(-1, 10)]
        [InlineData(10, -1)]
        public void NegatifStokVeyaCikisMiktariKabulEtmez(int stok, int cikis)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                StokTahminHesaplayici.Hesapla(stok, cikis));
        }
    }
}
