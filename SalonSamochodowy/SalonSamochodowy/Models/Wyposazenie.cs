namespace SalonSamochodowy.Models
{
    public class Wyposazenie
    {
        public int IdWyposazenia { get; set; }

        public int IdKategorii { get; set; }

        public string Nazwa { get; set; } = null!;

        public string? Opis { get; set; }

        public decimal Cena { get; set; }

        public KategoriaWyposazenia KategoriaWyposazenia { get; set; } = null!;

        public ICollection<ModelWyposazenie> ModelWyposazenia { get; set; } = new List<ModelWyposazenie>();

        public ICollection<KonfiguracjaWyposazenie> KonfiguracjaWyposazenia { get; set; } = new List<KonfiguracjaWyposazenie>();

        public ICollection<SamochodWyposazenie> SamochodWyposazenia { get; set; } = new List<SamochodWyposazenie>();

        public ICollection<SerwisPomoc> SerwisPomoc { get; set; } = new List<SerwisPomoc>();
    }
}