namespace SalonSamochodowy.Models
{
    public class Pracownik
    {
        public int IdPracownika { get; set; }

        public int IdRoli {  get; set; }
        public int IdStopnia { get; set; }
        public string Imie { get; set; } = null!;
        public string Nazwisko { get; set; } = null!;
        public DateOnly DataUrodzenia { get; set; }
            public DateOnly DataZatrudnienia {  get; set; }
        public string? Telefon {  get; set; }
        public string? Email {  get; set; }

        public Rola Rola { get; set; } = null!;
        public Stopien Stopien { get; set; } = null!;

        public ICollection<Sprzedaz> Sprzedaze { get; set; } = new List<Sprzedaz>();

        public ICollection<Serwis> SerwisyJakoSerwisant { get; set; } = new List<Serwis>();

        public ICollection<Serwis> SerwisyJakoSprzedawca { get; set; } = new List<Serwis>();
    }
}
