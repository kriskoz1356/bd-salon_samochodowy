namespace SalonSamochodowy.Models
{
    public class Status
    {
        public int IdStatusu { get; set; }

        public string Nazwa { get; set; } = null!;

        public ICollection<Samochod> Samochody { get; set; }
            = new List<Samochod>();
    }
}
