using Microsoft.EntityFrameworkCore;
using SalonSamochodowy.Models;

namespace SalonSamochodowy.Data
{
    public class SalonContext : DbContext
    {
        public SalonContext(DbContextOptions<SalonContext> options) : base(options) { } // Konstruktor
        // DBContextOptions - paramter przyjmujący pakiet ustwień dla różnych baz np posgresql

        public DbSet<Klient> Klienci => Set<Klient>(); // Każdy DBSet odpowiada jednej tabeli
    }
}
