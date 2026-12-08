
namespace SalonSamochodowy.Models
{
    public class Samochod
    {
        public int IdSamochodu { get; set; }

        public string Vin { get; set; } = null!;

        public int IdModelu { get; set; }

        public int IdSilnika { get; set; }

        public int IdStatusu { get; set; }

        public int RokProdukcji { get; set; }

        public string Kolor { get; set; } = null!;

        public int Przebieg { get; set; }

        public decimal Cena { get; set; }

        public Model Model { get; set; } = null!;

        public Silnik Silnik { get; set; } = null!;

        public Status Status { get; set; } = null!;

        public ICollection<Sprzedaz> Sprzedaze { get; set; } = new List<Sprzedaz>();

        public ICollection<SamochodWyposazenie> SamochodWyposazenia { get; set; } = new List<SamochodWyposazenie>();
    }
}
