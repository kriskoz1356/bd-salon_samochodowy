namespace SalonSamochodowy.Models
{
    public class Serwis
    {
        public int IdSerwisu { get; set; }

        public int IdPracownikaSerwis { get; set; }

        public int IdPracownikaSprzedaz { get; set; }

        public int IdKlienta { get; set; }

        public int? IdSamochodu { get; set; }

        public string? VinObcy { get; set; }

        public string? ModelObcy { get; set; }

        public string? NrRejestracyjnyObcy { get; set; }

        public DateOnly DataRozpoczecia { get; set; }

        public DateOnly? DataZakonczenia { get; set; }

        public string? Opis { get; set; }

        public string Status { get; set; } = null!;

        public Pracownik PracownikSerwis { get; set; } = null!;

        public Pracownik PracownikSprzedaz { get; set; } = null!;

        public Klient Klient { get; set; } = null!;

        public Samochod? Samochod { get; set; }

        public ICollection<SerwisPomoc> SerwisPomoc { get; set; } = new List<SerwisPomoc>();
    }
}