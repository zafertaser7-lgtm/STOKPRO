using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;

namespace StokSiparisYonetim.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporExcelController : Controller
    {
        private readonly AppDbContext _context;

        public RaporExcelController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Indir()
        {
            var urunler = await _context.Urunler
                .AsNoTracking()
                .OrderBy(x => x.UrunAdi)
                .Select(x => new { x.Id, x.UrunAdi, x.StokMiktari, x.Fiyat })
                .ToListAsync();

            var siparisler = await _context.Siparisler
                .AsNoTracking()
                .OrderByDescending(x => x.SiparisTarihi)
                .Select(x => new
                {
                    x.Id,
                    MusteriAdi = x.Musteri != null ? x.Musteri.AdSoyad : "-",
                    x.SiparisTarihi,
                    x.Durum,
                    x.ToplamTutar
                })
                .ToListAsync();

            var hareketler = await _context.StokHareketleri
                .AsNoTracking()
                .OrderByDescending(x => x.IslemTarihi)
                .Select(x => new
                {
                    UrunAdi = x.Urun != null ? x.Urun.UrunAdi : "-",
                    x.HareketTuru,
                    x.Miktar,
                    x.OncekiStok,
                    x.SonrakiStok,
                    x.IslemNedeni,
                    x.IslemTarihi
                })
                .ToListAsync();

            using var workbook = new XLWorkbook();

            var urunSayfasi = workbook.Worksheets.Add("Ürünler");
            string[] urunBasliklari = { "Ürün No", "Ürün Adı", "Stok", "Birim Fiyat", "Stok Değeri" };
            for (var i = 0; i < urunBasliklari.Length; i++) urunSayfasi.Cell(1, i + 1).Value = urunBasliklari[i];
            var satir = 2;
            foreach (var u in urunler)
            {
                urunSayfasi.Cell(satir, 1).Value = u.Id;
                urunSayfasi.Cell(satir, 2).Value = u.UrunAdi;
                urunSayfasi.Cell(satir, 3).Value = u.StokMiktari;
                urunSayfasi.Cell(satir, 4).Value = u.Fiyat;
                urunSayfasi.Cell(satir, 5).Value = u.StokMiktari * u.Fiyat;
                satir++;
            }
            Bicimlendir(urunSayfasi, urunBasliklari.Length);
            urunSayfasi.Column(4).Style.NumberFormat.Format = "#,##0.00 ₺";
            urunSayfasi.Column(5).Style.NumberFormat.Format = "#,##0.00 ₺";

            var siparisSayfasi = workbook.Worksheets.Add("Siparişler");
            string[] siparisBasliklari = { "Sipariş No", "Müşteri", "Tarih", "Durum", "Toplam Tutar" };
            for (var i = 0; i < siparisBasliklari.Length; i++) siparisSayfasi.Cell(1, i + 1).Value = siparisBasliklari[i];
            satir = 2;
            foreach (var s in siparisler)
            {
                siparisSayfasi.Cell(satir, 1).Value = s.Id;
                siparisSayfasi.Cell(satir, 2).Value = s.MusteriAdi;
                siparisSayfasi.Cell(satir, 3).Value = s.SiparisTarihi;
                siparisSayfasi.Cell(satir, 4).Value = s.Durum;
                siparisSayfasi.Cell(satir, 5).Value = s.ToplamTutar;
                satir++;
            }
            Bicimlendir(siparisSayfasi, siparisBasliklari.Length);
            siparisSayfasi.Column(3).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";
            siparisSayfasi.Column(5).Style.NumberFormat.Format = "#,##0.00 ₺";

            var hareketSayfasi = workbook.Worksheets.Add("Stok Hareketleri");
            string[] hareketBasliklari = { "Ürün", "İşlem", "Miktar", "Önceki Stok", "Sonraki Stok", "İşlem Nedeni", "Tarih" };
            for (var i = 0; i < hareketBasliklari.Length; i++) hareketSayfasi.Cell(1, i + 1).Value = hareketBasliklari[i];
            satir = 2;
            foreach (var h in hareketler)
            {
                hareketSayfasi.Cell(satir, 1).Value = h.UrunAdi;
                hareketSayfasi.Cell(satir, 2).Value = h.HareketTuru;
                hareketSayfasi.Cell(satir, 3).Value = h.Miktar;
                hareketSayfasi.Cell(satir, 4).Value = h.OncekiStok;
                hareketSayfasi.Cell(satir, 5).Value = h.SonrakiStok;
                hareketSayfasi.Cell(satir, 6).Value = h.IslemNedeni;
                hareketSayfasi.Cell(satir, 7).Value = h.IslemTarihi;
                satir++;
            }
            Bicimlendir(hareketSayfasi, hareketBasliklari.Length);
            hareketSayfasi.Column(7).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var fileName = $"STOKPRO_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private static void Bicimlendir(IXLWorksheet worksheet, int columnCount)
        {
            var header = worksheet.Range(1, 1, 1, columnCount);
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1D3557");
            header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            worksheet.SheetView.FreezeRows(1);
            worksheet.RangeUsed()?.SetAutoFilter();
            worksheet.Columns().AdjustToContents();
        }
    }
}
