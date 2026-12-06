
using Microsoft.EntityFrameworkCore;
using SalonSamochodowy.Models;

namespace SalonSamochodowy.Data
{
    public class SalonContext : DbContext
    {
        public DbSet<SalonSamochodowy.Models.Klient> Klient { get; set; } = default!;
        public SalonContext(DbContextOptions<SalonContext> options)
            : base(options)
        {
        }

        public DbSet<Klient> Klienci => Set<Klient>();
        public DbSet<Samochod> Samochody => Set<Samochod>();
        public DbSet<Status> Statusy => Set<Status>();
        public DbSet<Model> Modele => Set<Model>();
        public DbSet<Silnik> Silniki => Set<Silnik>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Klient
            modelBuilder.Entity<Klient>(entity =>
            {
                entity.ToTable("klient");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("id_klienta")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Imie)
                    .HasColumnName("imie")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Nazwisko)
                    .HasColumnName("nazwisko")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Telefon)
                    .HasColumnName("nr_tel")
                    .HasMaxLength(20);

                entity.Property(x => x.Email)
                    .HasColumnName("email")
                    .HasMaxLength(255);
            });

            // Status
            modelBuilder.Entity<Status>(entity =>
            {
                entity.ToTable("status");

                entity.HasKey(x => x.IdStatusu);

                entity.Property(x => x.IdStatusu)
                    .HasColumnName("id_statusu")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Nazwa)
                    .HasColumnName("nazwa")
                    .HasMaxLength(100)
                    .IsRequired();
            });

            // Model
            modelBuilder.Entity<Model>(entity =>
            {
                entity.ToTable("model");

                entity.HasKey(x => x.IdModelu);

                entity.Property(x => x.IdModelu)
                    .HasColumnName("id_modelu")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Nazwa)
                    .HasColumnName("nazwa")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.TypNadwozia)
                    .HasColumnName("typ_nadwozia")
                    .HasMaxLength(100)
                    .IsRequired();
            });

            // Silnik
            modelBuilder.Entity<Silnik>(entity =>
            {
                entity.ToTable("silnik");

                entity.HasKey(x => x.IdSilnika);

                entity.Property(x => x.IdSilnika)
                    .HasColumnName("id_silnika")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Paliwo)
                    .HasColumnName("paliwo")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.Pojemnosc)
                    .HasColumnName("pojemnosc")
                    .HasColumnType("numeric(5,2)")
                    .IsRequired();

                entity.Property(x => x.Moc)
                    .HasColumnName("moc")
                    .IsRequired();

                entity.Property(x => x.SkrzyniaBieg)
                    .HasColumnName("skrzynia_bieg")
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // Samochod
            modelBuilder.Entity<Samochod>(entity =>
            {
                entity.ToTable("samochod", table =>
                {
                    table.HasCheckConstraint(
                        "ck_samochod_rok",
                        "rok_produkcji BETWEEN 1900 AND 2100");

                    table.HasCheckConstraint(
                        "ck_samochod_przebieg",
                        "przebieg >= 0");

                    table.HasCheckConstraint(
                        "ck_samochod_cena",
                        "cena >= 0");
                });

                entity.HasKey(x => x.IdSamochodu);

                entity.HasIndex(x => x.Vin)
                    .IsUnique();

                entity.Property(x => x.IdSamochodu)
                    .HasColumnName("id_samochodu")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Vin)
                    .HasColumnName("vin")
                    .HasMaxLength(17)
                    .IsRequired();

                entity.Property(x => x.IdModelu)
                    .HasColumnName("id_modelu")
                    .IsRequired();

                entity.Property(x => x.IdSilnika)
                    .HasColumnName("id_silnika")
                    .IsRequired();

                entity.Property(x => x.IdStatusu)
                    .HasColumnName("id_statusu")
                    .IsRequired();

                entity.Property(x => x.RokProdukcji)
                    .HasColumnName("rok_produkcji");

                entity.Property(x => x.Kolor)
                    .HasColumnName("kolor")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.Przebieg)
                    .HasColumnName("przebieg");

                entity.Property(x => x.Cena)
                    .HasColumnName("cena")
                    .HasColumnType("numeric(10,2)")
                    .IsRequired();

                // Samochod - Model
                entity.HasOne(x => x.Model)
                    .WithMany(x => x.Samochody)
                    .HasForeignKey(x => x.IdModelu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                // Samochod - Silnik
                entity.HasOne(x => x.Silnik)
                    .WithMany(x => x.Samochody)
                    .HasForeignKey(x => x.IdSilnika)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                // Samochod - Status
                entity.HasOne(x => x.Status)
                    .WithMany(x => x.Samochody)
                    .HasForeignKey(x => x.IdStatusu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
