namespace SalonSamochodowy.Models
{
    public class KonfiguracjaWyposazenie
    {
        public int IdKonfiguracji { get; set; }

        public int IdWyposazenia { get; set; }

        public decimal Cena { get; set; }

        public Konfiguracja Konfiguracja { get; set; } = null!;

        public Wyposazenie Wyposazenie { get; set; } = null!;
    }
}