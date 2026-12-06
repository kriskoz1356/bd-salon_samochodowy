namespace SalonSamochodowy.Models
{
    public class Stopien
    {
        public int IdStopnia { get; set; }
        public string Nazwa { get; set; } = null!;

        public ICollection<Pracownik> Pracownicy { get; set; } = new List<Pracownik>();
    }
}
