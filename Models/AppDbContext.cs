
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Veritabanı tabloları
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<UrunDepoKonumu> UrunDepoKonumlari { get; set; } = null!;

        public DbSet<Marka> Markalar { get; set; }
        public DbSet<UrunModeli> UrunModelleri { get; set; }
        public DbSet<Tedarikci> Tedarikciler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetayi> SiparisDetaylari { get; set; }
        public DbSet<StokHareketi> StokHareketleri { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // KATEGORİ AYARLARI
            modelBuilder.Entity<Kategori>(entity =>
            {
                entity.Property(k => k.KategoriAdi)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(k => k.KategoriAdi)
                    .IsUnique();
            });
            modelBuilder.Entity<StokHareketi>(entity =>
            {
                entity.Property(x => x.HareketTuru)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.IslemNedeni)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Aciklama)
                    .HasMaxLength(500);

                entity.HasIndex(x => x.IslemTarihi);

                entity.HasOne(x => x.Urun)
                    .WithMany()
                    .HasForeignKey(x => x.UrunId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Siparis)
                    .WithMany()
                    .HasForeignKey(x => x.SiparisId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // MARKA AYARLARI
            modelBuilder.Entity<Marka>(entity =>
            {
                entity.Property(m => m.MarkaAdi)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(m => m.MarkaAdi)
                    .IsUnique();

                entity.HasData(
                    new Marka { Id = 1, MarkaAdi = "Acer" },
                    new Marka { Id = 2, MarkaAdi = "Apple" },
                    new Marka { Id = 3, MarkaAdi = "ASUS" },
                    new Marka { Id = 4, MarkaAdi = "Canon" },
                    new Marka { Id = 5, MarkaAdi = "Corsair" },
                    new Marka { Id = 6, MarkaAdi = "Dell" },
                    new Marka { Id = 7, MarkaAdi = "HP" },
                    new Marka { Id = 8, MarkaAdi = "Huawei" },
                    new Marka { Id = 9, MarkaAdi = "JBL" },
                    new Marka { Id = 10, MarkaAdi = "Lenovo" },
                    new Marka { Id = 11, MarkaAdi = "Logitech" },
                    new Marka { Id = 12, MarkaAdi = "Microsoft" },
                    new Marka { Id = 13, MarkaAdi = "MSI" },
                    new Marka { Id = 14, MarkaAdi = "Philips" },
                    new Marka { Id = 15, MarkaAdi = "Razer" },
                    new Marka { Id = 16, MarkaAdi = "Samsung" },
                    new Marka { Id = 17, MarkaAdi = "Sony" },
                    new Marka { Id = 18, MarkaAdi = "TP-Link" },
                    new Marka { Id = 19, MarkaAdi = "Xiaomi" }
                );
            });

            // ÜRÜN MODELİ AYARLARI
            modelBuilder.Entity<UrunModeli>(entity =>
            {
                entity.Property(m => m.ModelAdi)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(m => new
                {
                    m.MarkaId,
                    m.KategoriId,
                    m.ModelAdi
                }).IsUnique();

                entity.HasOne(m => m.Marka)
                    .WithMany()
                    .HasForeignKey(m => m.MarkaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Kategori)
                    .WithMany()
                    .HasForeignKey(m => m.KategoriId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // TEDARİKÇİ AYARLARI
            modelBuilder.Entity<Tedarikci>(entity =>
            {
                entity.Property(t => t.FirmaAdi)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(t => t.FirmaAdi);
            });


            // ÜRÜN AYARLARI
            modelBuilder.Entity<Urun>(entity =>
            {
                entity.Property(u => u.Fiyat)
                    .HasPrecision(18, 2);

                entity.HasIndex(u => u.UrunAdi);
                entity.HasIndex(u => u.UrunModeliId);
                entity.HasIndex(u => u.MarkaId);

                entity.HasOne(u => u.Marka)
                    .WithMany(m => m.Urunler)
                    .HasForeignKey(u => u.MarkaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Kategori)
                    .WithMany(k => k.Urunler)
                    .HasForeignKey(u => u.KategoriId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Tedarikci)
                    .WithMany(t => t.Urunler)
                    .HasForeignKey(u => u.TedarikciId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.UrunModeli)
                    .WithMany(m => m.Urunler)
                    .HasForeignKey(u => u.UrunModeliId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // MÜŞTERİ AYARLARI
            modelBuilder.Entity<Musteri>(entity =>
            {
                entity.Property(m => m.AdSoyad)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(m => m.Email);
            });

            // SİPARİŞ AYARLARI
            modelBuilder.Entity<Siparis>(entity =>
            {
                entity.Property(s => s.ToplamTutar)
                    .HasPrecision(18, 2);

                entity.Property(s => s.Durum)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasIndex(s => s.SiparisTarihi);

                entity.HasOne(s => s.Musteri)
                    .WithMany(m => m.Siparisler)
                    .HasForeignKey(s => s.MusteriId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // SİPARİŞ DETAYLARI AYARLARI
            modelBuilder.Entity<SiparisDetayi>(entity =>
            {
                entity.Property(sd => sd.BirimFiyat)
                    .HasPrecision(18, 2);

                entity.HasOne(sd => sd.Siparis)
                    .WithMany(s => s.SiparisDetaylari)
                    .HasForeignKey(sd => sd.SiparisId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(sd => sd.Urun)
                    .WithMany(u => u.SiparisDetaylari)
                    .HasForeignKey(sd => sd.UrunId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
