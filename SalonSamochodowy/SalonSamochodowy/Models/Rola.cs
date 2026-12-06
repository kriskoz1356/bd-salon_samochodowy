namespace SalonSamochodowy.Models
{
    public class Rola
    {
        public int IdRoli { get; set; }
        public string Nazwa { get; set; } = null!;

        public ICollection<Pracownik> Pracownicy { get; set; } = new List<Pracownik>();
    }
}
