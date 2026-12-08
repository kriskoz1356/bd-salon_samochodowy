namespace SalonSamochodowy.Models
{
    public class ModelWyposazenie
    {
        public int IdModelu { get; set; }

        public int IdWyposazenia { get; set; }

        public decimal Cena { get; set; }

        public bool Dostepnosc { get; set; } = true;

        public Model Model { get; set; } = null!;

        public Wyposazenie Wyposazenie { get; set; } = null!;
    }
}