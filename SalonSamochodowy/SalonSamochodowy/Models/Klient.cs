using System.ComponentModel.DataAnnotations;

namespace SalonSamochodowy.Models
{
    public class Klient
    {
        
        public int Id { get; set; }

        [RegularExpression(@"^[a-zA-ZąćęłńóśźżĄĆĘŁŃÓŚŹŻ]+$",
            ErrorMessage = "Imię może zawierać tylko litery.")]
        public string Imie { get; set; } = null!;

        [RegularExpression(@"^[a-zA-ZąćęłńóśźżĄĆĘŁŃÓŚŹŻ]+$",
            ErrorMessage = "Imię może zawierać tylko litery.")]
        public string Nazwisko { get; set; } = null!;

        [Required(ErrorMessage = "Numer telefonu jest wymagany")]
        [RegularExpression(@"^\+\d{1,3}[ -]?\d{3}[ -]?\d{3}[ -]?\d{3}$",
        ErrorMessage = "Podaj poprawny numer telefonu, np. +48 111 222 333")]
        //\d{1,3} - kod kraju
        //[ -]? – opcjonalna spacja lub myślnik
        public string Telefon { get; set; } = null!;

        [Phone]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail (musi zawierać znak @).")]
        public string? Email { get; set; }
    }
}
