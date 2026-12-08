namespace SalonSamochodowy.Models
{
    public class SamochodWyposazenie
    {
        public int IdSamochodu { get; set; }

        public int IdWyposazenia { get; set; }

        public decimal Cena { get; set; }

        public Samochod Samochod { get; set; } = null!;

        public Wyposazenie Wyposazenie { get; set; } = null!;
    }
}