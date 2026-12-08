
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
        public DbSet<Rola> Role => Set<Rola>();
        public DbSet<Stopien> Stopnie => Set<Stopien>();
        public DbSet<Pracownik> Pracownicy => Set<Pracownik>();
        public DbSet<Sprzedaz> Sprzedaze => Set<Sprzedaz>();
        public DbSet<KategoriaWyposazenia> KategoriaWyposazenia => Set<KategoriaWyposazenia>();
        public DbSet<Wyposazenie> Wyposazenie => Set<Wyposazenie>();
        public DbSet<ModelWyposazenie> ModelWyposazenie => Set<ModelWyposazenie>();
        public DbSet<Konfiguracja> Konfiguracje => Set<Konfiguracja>();
        public DbSet<KonfiguracjaWyposazenie> KonfiguracjeWyposazenia => Set<KonfiguracjaWyposazenie>();
        public DbSet<SamochodWyposazenie> SamochodWyposazenie => Set<SamochodWyposazenie>();
        public DbSet<Serwis> Serwis => Set<Serwis>();
        public DbSet<SerwisPomoc> SerwisPomoc => Set<SerwisPomoc>();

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

            //Rola

            modelBuilder.Entity<Rola>(entity =>
            {
                entity.ToTable("rola");
                entity.HasKey(x => x.IdRoli);
                entity.Property(x => x.IdRoli)
                    .HasColumnName("id_roli");
                entity.Property(x => x.Nazwa)
                    .HasColumnName("nazwa").HasMaxLength(100).IsRequired();
            });

            // Stopien
            modelBuilder.Entity<Stopien>(entity =>
            {
                entity.ToTable("stopien");
                entity.HasKey(x => x.IdStopnia);
                entity.Property(x => x.IdStopnia).HasColumnName("id_stop").ValueGeneratedOnAdd();
                entity.Property(x => x.Nazwa).HasColumnName("nazwa").HasMaxLength(100).IsRequired();
            });

            // Pracownik
            modelBuilder.Entity<Pracownik>(entity =>
            {
                entity.ToTable("pracownik");
                entity.HasKey(x => x.IdPracownika);

                entity.Property(x => x.IdPracownika).HasColumnName("id_prac").ValueGeneratedOnAdd();
                entity.Property(x => x.IdRoli).HasColumnName("id_roli").IsRequired();
                entity.Property(x => x.IdStopnia).HasColumnName("id_stop").IsRequired();
                entity.Property(x => x.Imie).HasColumnName("imie").HasMaxLength(100).IsRequired();
                entity.Property(x => x.Nazwisko).HasColumnName("nazwisko").HasMaxLength(100).IsRequired();
                entity.Property(x => x.DataUrodzenia).HasColumnName("data_ur").IsRequired();
                entity.Property(x => x.DataZatrudnienia).HasColumnName("data_zatr").IsRequired();
                entity.Property(x => x.Telefon).HasColumnName("nr_tel").HasMaxLength(20);
                entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(255);

                entity.HasOne(x => x.Rola)
                    .WithMany(x => x.Pracownicy)
                    .HasForeignKey(x => x.IdRoli)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Stopien)
                    .WithMany(x => x.Pracownicy)
                    .HasForeignKey(x => x.IdStopnia)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Sprzedaz
            modelBuilder.Entity<Sprzedaz>(entity =>
            {
                entity.ToTable("sprzedaz", table =>
                {
                    table.HasCheckConstraint("ck_sprzedaz_kwota", "kwota >= 0");
                });

                entity.HasKey(x => x.IdSprzedazy);

                entity.Property(x => x.IdSprzedazy)
                    .HasColumnName("id_sprzedazy")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.IdKlienta)
                    .HasColumnName("id_klienta")
                    .IsRequired();

                entity.Property(x => x.IdSamochodu)
                    .HasColumnName("id_samochodu")
                    .IsRequired();

                entity.Property(x => x.DataSprzedazy)
                    .HasColumnName("data_sprzedazy")
                    .IsRequired();

                entity.Property(x => x.Kwota)
                    .HasColumnName("kwota")
                    .HasColumnType("numeric(12,2)")
                    .IsRequired();

                entity.Property(x => x.Status)
                    .HasColumnName("status")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.IdPracownika).HasColumnName("id_prac").IsRequired();

                entity.HasOne(x => x.Pracownik)
                    .WithMany(x => x.Sprzedaze)
                    .HasForeignKey(x => x.IdPracownika)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                // Sprzedaz - Klient (1 klient : N sprzedaży)
                entity.HasOne(x => x.Klient)
                    .WithMany(x => x.Sprzedaze)
                    .HasForeignKey(x => x.IdKlienta)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                // Sprzedaz - Samochod (1 samochód : N sprzedaży)
                entity.HasOne(x => x.Samochod)
                    .WithMany(x => x.Sprzedaze)
                    .HasForeignKey(x => x.IdSamochodu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // KategoriaWyposazenia
            modelBuilder.Entity<KategoriaWyposazenia>(entity =>
            {
                entity.ToTable("kategoria_wyposazenia");
                entity.HasKey(x => x.IdKategorii);
                entity.Property(x => x.IdKategorii).HasColumnName("id_kategorii").ValueGeneratedOnAdd();
                entity.Property(x => x.Nazwa).HasColumnName("nazwa").HasMaxLength(100).IsRequired();
            });

            // Wyposazenie
            modelBuilder.Entity<Wyposazenie>(entity =>
            {
                entity.ToTable("wyposazenie");
                entity.HasKey(x => x.IdWyposazenia);
                entity.Property(x => x.IdWyposazenia).HasColumnName("id_wypos").ValueGeneratedOnAdd();
                entity.Property(x => x.IdKategorii).HasColumnName("id_kategorii").IsRequired();
                entity.Property(x => x.Nazwa).HasColumnName("nazwa").HasMaxLength(150).IsRequired();
                entity.Property(x => x.Opis).HasColumnName("opis");
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();

                entity.HasOne(x => x.KategoriaWyposazenia)
                    .WithMany(x => x.Wyposazenia)
                    .HasForeignKey(x => x.IdKategorii)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ModelWyposazenie
            modelBuilder.Entity<ModelWyposazenie>(entity =>
            {
                entity.ToTable("model_wyposaz");
                entity.HasKey(x => new { x.IdModelu, x.IdWyposazenia });
                entity.Property(x => x.IdModelu).HasColumnName("id_modelu");
                entity.Property(x => x.IdWyposazenia).HasColumnName("id_wypos");
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();
                entity.Property(x => x.Dostepnosc).HasColumnName("dostepnosc").IsRequired();

                entity.HasOne(x => x.Model)
                    .WithMany(x => x.ModelWyposazenia)
                    .HasForeignKey(x => x.IdModelu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Wyposazenie)
                    .WithMany(x => x.ModelWyposazenia)
                    .HasForeignKey(x => x.IdWyposazenia)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Konfiguracja
            modelBuilder.Entity<Konfiguracja>(entity =>
            {
                entity.ToTable("konfiguracja");
                entity.HasKey(x => x.IdKonfiguracji);
                entity.Property(x => x.IdKonfiguracji).HasColumnName("id_konfig").ValueGeneratedOnAdd();
                entity.Property(x => x.IdModelu).HasColumnName("id_modelu").IsRequired();
                entity.Property(x => x.IdSilnika).HasColumnName("id_silnika").IsRequired();
                entity.Property(x => x.IdKlienta).HasColumnName("id_klienta").IsRequired();
                entity.Property(x => x.Kolor).HasColumnName("kolor").HasMaxLength(50).IsRequired();
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();
                entity.Property(x => x.DataUtworzenia).HasColumnName("data_utw").IsRequired();

                entity.HasOne(x => x.Model)
                    .WithMany(x => x.Konfiguracje)
                    .HasForeignKey(x => x.IdModelu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Silnik)
                    .WithMany(x => x.Konfiguracje)
                    .HasForeignKey(x => x.IdSilnika)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Klient)
                    .WithMany(x => x.Konfiguracje)
                    .HasForeignKey(x => x.IdKlienta)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // KonfiguracjaWyposazenie
            modelBuilder.Entity<KonfiguracjaWyposazenie>(entity =>
            {
                entity.ToTable("konfiguracja_wyposaz");
                entity.HasKey(x => new { x.IdKonfiguracji, x.IdWyposazenia });
                entity.Property(x => x.IdKonfiguracji).HasColumnName("id_konfig");
                entity.Property(x => x.IdWyposazenia).HasColumnName("id_wypos");
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();

                entity.HasOne(x => x.Konfiguracja)
                    .WithMany(x => x.KonfiguracjaWyposazenia)
                    .HasForeignKey(x => x.IdKonfiguracji)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Wyposazenie)
                    .WithMany(x => x.KonfiguracjaWyposazenia)
                    .HasForeignKey(x => x.IdWyposazenia)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // SamochodWyposazenie
            modelBuilder.Entity<SamochodWyposazenie>(entity =>
            {
                entity.ToTable("samochod_wyposaz");
                entity.HasKey(x => new { x.IdSamochodu, x.IdWyposazenia });
                entity.Property(x => x.IdSamochodu).HasColumnName("id_samochodu");
                entity.Property(x => x.IdWyposazenia).HasColumnName("id_wypos");
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();

                entity.HasOne(x => x.Samochod)
                    .WithMany(x => x.SamochodWyposazenia)
                    .HasForeignKey(x => x.IdSamochodu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Wyposazenie)
                    .WithMany(x => x.SamochodWyposazenia)
                    .HasForeignKey(x => x.IdWyposazenia)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Serwis
            modelBuilder.Entity<Serwis>(entity =>
            {
                entity.ToTable("serwis");
                entity.HasKey(x => x.IdSerwisu);
                entity.Property(x => x.IdSerwisu).HasColumnName("id_serwisu").ValueGeneratedOnAdd();
                entity.Property(x => x.IdPracownikaSerwis).HasColumnName("id_prac_ser").IsRequired();
                entity.Property(x => x.IdPracownikaSprzedaz).HasColumnName("id_prac_spr").IsRequired();
                entity.Property(x => x.IdKlienta).HasColumnName("id_klienta").IsRequired();
                entity.Property(x => x.IdSamochodu).HasColumnName("id_samochodu");
                entity.Property(x => x.VinObcy).HasColumnName("vin_obcy").HasMaxLength(17);
                entity.Property(x => x.ModelObcy).HasColumnName("model_obcy").HasMaxLength(100);
                entity.Property(x => x.NrRejestracyjnyObcy).HasColumnName("nr_rejestr_obcy").HasMaxLength(15);
                entity.Property(x => x.DataRozpoczecia).HasColumnName("data_rozp").IsRequired();
                entity.Property(x => x.DataZakonczenia).HasColumnName("data_zak");
                entity.Property(x => x.Opis).HasColumnName("opis");
                entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(50).IsRequired();

                entity.HasOne(x => x.PracownikSerwis)
                    .WithMany(x => x.SerwisyJakoSerwisant)
                    .HasForeignKey(x => x.IdPracownikaSerwis)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.PracownikSprzedaz)
                    .WithMany(x => x.SerwisyJakoSprzedawca)
                    .HasForeignKey(x => x.IdPracownikaSprzedaz)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Klient)
                    .WithMany(x => x.Serwisy)
                    .HasForeignKey(x => x.IdKlienta)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Samochod)
                    .WithMany()
                    .HasForeignKey(x => x.IdSamochodu)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // SerwisPomoc
            modelBuilder.Entity<SerwisPomoc>(entity =>
            {
                entity.ToTable("serwis_pomoc");
                entity.HasKey(x => x.IdSerwisPomoc);
                entity.Property(x => x.IdSerwisPomoc).HasColumnName("id_serw_pom").ValueGeneratedOnAdd();
                entity.Property(x => x.IdSerwisu).HasColumnName("id_serwisu").IsRequired();
                entity.Property(x => x.IdWyposazenia).HasColumnName("id_wypos").IsRequired();
                entity.Property(x => x.Typ).HasColumnName("typ").HasMaxLength(50).IsRequired();
                entity.Property(x => x.Nazwa).HasColumnName("nazwa").HasMaxLength(150).IsRequired();
                entity.Property(x => x.Ilosc).HasColumnName("ilosc").IsRequired();
                entity.Property(x => x.Cena).HasColumnName("cena").HasColumnType("numeric(12,2)").IsRequired();

                entity.HasOne(x => x.Serwis)
                    .WithMany(x => x.SerwisPomoc)
                    .HasForeignKey(x => x.IdSerwisu)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Wyposazenie)
                    .WithMany(x => x.SerwisPomoc)
                    .HasForeignKey(x => x.IdWyposazenia)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
