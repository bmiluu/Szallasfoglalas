using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalas.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Az értékelés megadása kötelező!")]
        [Range(1, 5, ErrorMessage = "Az értékelés 1 és 5 közötti szám kell legyen!")]
        public int Rating { get; set; }
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Az értékelés dátumának megadása kötelező!")]
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "A foglalás azonosítójának megadása kötelező!")]
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
    }
}
