using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalas.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "A név megadása kötelező.")]
        [StringLength(100, ErrorMessage = "A név maximum 100 karakter lehet.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Az email cím megadása kötelező.")]
        [EmailAddress(ErrorMessage = "Érvénytelen email cím.")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Érvénytelen telefonszám.")]
        public string Phone { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
