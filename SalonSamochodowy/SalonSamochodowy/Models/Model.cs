namespace SalonSamochodowy.Models
{
    public class Model
    {
        public int IdModelu { get; set; }

        public string Nazwa { get; set; } = null!;

        public string TypNadwozia { get; set; } = null!;

        public ICollection<Samochod> Samochody { get; set; }
            = new List<Samochod>();

        public ICollection<Konfiguracja> Konfiguracje { get; set; }
            = new List<Konfiguracja>();

        public ICollection<ModelWyposazenie> ModelWyposazenia { get; set; }
            = new List<ModelWyposazenie>();
    }
}
