namespace SalonSamochodowy.Models
{
    public class KategoriaWyposazenia
    {
        public int IdKategorii { get; set; }

        public string Nazwa { get; set; } = null!;

        public ICollection<Wyposazenie> Wyposazenia { get; set; } = new List<Wyposazenie>();
    }
}