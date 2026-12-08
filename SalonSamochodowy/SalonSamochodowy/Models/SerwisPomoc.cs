namespace SalonSamochodowy.Models
{
    public class SerwisPomoc
    {
        public int IdSerwisPomoc { get; set; }

        public int IdSerwisu { get; set; }

        public int IdWyposazenia { get; set; }

        public string Typ { get; set; } = null!;

        public string Nazwa { get; set; } = null!;

        public int Ilosc { get; set; } = 1;

        public decimal Cena { get; set; }

        public Serwis Serwis { get; set; } = null!;

        public Wyposazenie Wyposazenie { get; set; } = null!;
    }
}