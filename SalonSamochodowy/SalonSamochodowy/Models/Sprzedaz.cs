namespace SalonSamochodowy.Models
{
    public class Sprzedaz
    {
        public int IdSprzedazy { get; set; }

        public int IdSamochodu { get; set; }

        public int IdKlienta { get; set; }
        public int IdPracownika { get; set; }

        
        public DateTime DataSprzedazy { get; set; }
        public decimal Kwota {  get; set; }
        public string Status { get; set; } = null!;
        
        public Pracownik Pracownik { get; set; } = null!;
        public Klient Klient { get; set; } = null!;
        public Samochod Samochod { get; set; } = null!;

    }
}
