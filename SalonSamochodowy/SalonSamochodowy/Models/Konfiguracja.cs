namespace SalonSamochodowy.Models
{
    public class Konfiguracja
    {
        public int IdKonfiguracji { get; set; }

        public int IdModelu { get; set; }

        public int IdSilnika { get; set; }

        public int IdKlienta { get; set; }

        public string Kolor { get; set; } = null!;

        public decimal Cena { get; set; }

        public DateTime DataUtworzenia { get; set; }

        public Model Model { get; set; } = null!;

        public Silnik Silnik { get; set; } = null!;

        public Klient Klient { get; set; } = null!;

        public ICollection<KonfiguracjaWyposazenie> KonfiguracjaWyposazenia { get; set; } = new List<KonfiguracjaWyposazenie>();
    }
}