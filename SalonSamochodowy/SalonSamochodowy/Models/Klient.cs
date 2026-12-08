namespace SalonSamochodowy.Models
{
    public class Klient
    {
        public int Id { get; set; }

        public string Imie { get; set; } = null!;

        public string Nazwisko { get; set; } = null!;

        public string? Telefon { get; set; }

        public string? Email { get; set; }


        public ICollection<Sprzedaz> Sprzedaze { get; set;} = new List<Sprzedaz>();

        public ICollection<Konfiguracja> Konfiguracje { get; set; } = new List<Konfiguracja>();

        public ICollection<Serwis> Serwisy { get; set; } = new List<Serwis>();
    }
}
