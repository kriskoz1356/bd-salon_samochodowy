namespace SalonSamochodowy.Models
{
    public class Silnik
    {
        public int IdSilnika { get; set; }

        public string Paliwo { get; set; } = null!;

        public decimal Pojemnosc { get; set; }

        public int Moc { get; set; }

        public string SkrzyniaBieg { get; set; } = null!;

        public ICollection<Samochod> Samochody { get; set; }
            = new List<Samochod>();

        public ICollection<Konfiguracja> Konfiguracje { get; set; }
            = new List<Konfiguracja>();
    }
}
