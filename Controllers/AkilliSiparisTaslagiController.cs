using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin,Personel")]
    public class AkilliSiparisTaslagiController : Controller
    {
        private readonly AppDbContext _context;

        public AkilliSiparisTaslagiController(AppDbContext context)
        {
            _context = context;
        }

        // Tedarikçiye gönderilmek üzere Excel'de açılabilen CSV taslağı üretir.
        // Bu işlem gerçek satın alma siparişi oluşturmaz.
        [HttpGet]
        public async Task<IActionResult> TedarikciCsv(int id)
        {
            var tedarikci = await _context.Tedarikciler
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.FirmaAdi)
                .FirstOrDefaultAsync();

            if (tedarikci == null)
                return NotFound();

            var baslangic = DateTime.Now.AddDays(-30);
            var cikislar = await _context.StokHareketleri
                .AsNoTracking()
                .Where(x => x.HareketTuru == "Çıkış" && x.IslemTarihi >= baslangic)
                .GroupBy(x => x.UrunId)
                .Select(g => new { UrunId = g.Key, Toplam = g.Sum(x => x.Miktar) })
                .ToDictionaryAsync(x => x.UrunId, x => x.Toplam);

            var urunler = await _context.Urunler
                .AsNoTracking()
                .Where(x => x.TedarikciId == id)
                .OrderBy(x => x.UrunAdi)
                .Select(x => new { x.Id, x.UrunAdi, x.StokMiktari, x.Fiyat })
                .ToListAsync();

            var satirlar = new List<string>
            {
                "Tedarikçi;Ürün No;Ürün Adı;Mevcut Stok;Son 30 Gün Çıkış;Önerilen Adet;Kayıtlı Birim Fiyat"
            };

            foreach (var urun in urunler)
            {
                cikislar.TryGetValue(urun.Id, out var son30GunCikis);
                var hedefStok = (int)Math.Ceiling(Convert.ToDecimal(son30GunCikis)); var onerilen = Math.Max(0, hedefStok - urun.StokMiktari);
                if (onerilen <= 0)
                    continue;

                satirlar.Add(string.Join(";", new[]
                {
                    Csv( tedarikci ),
                    urun.Id.ToString(CultureInfo.InvariantCulture),
                    Csv(urun.UrunAdi),
                    urun.StokMiktari.ToString(CultureInfo.InvariantCulture),
                    son30GunCikis.ToString(CultureInfo.InvariantCulture),
                    onerilen.ToString(CultureInfo.InvariantCulture),
                    urun.Fiyat.ToString("0.00", CultureInfo.InvariantCulture)
                }));
            }

            if (satirlar.Count == 1)
                satirlar.Add("Öneri bulunamadı;;;;;;");

            var icerik = "\uFEFF" + string.Join(Environment.NewLine, satirlar);
            var bytes = Encoding.UTF8.GetBytes(icerik);
            var dosyaAdi = $"STOKPRO_SatinAlma_Taslagi_Tedarikci_{id}_{DateTime.Now:yyyyMMdd}.csv";

            return File(bytes, "text/csv; charset=utf-8", dosyaAdi);
        }

        private static string Csv(string? value)
        {
            value ??= string.Empty;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
