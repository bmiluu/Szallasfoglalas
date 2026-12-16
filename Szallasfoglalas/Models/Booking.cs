using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalas.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Becsekkolás dátumának megadása kötelező!")]
        public DateTime CheckIn { get; set; }

        [Required(ErrorMessage = "Kicsekkolás dátumának megadása kötelező!")]
        public DateTime CheckOut { get; set; }

        [Required(ErrorMessage = "Vendégek számának megadása kötelező!")]
        [Range(1, int.MaxValue, ErrorMessage = "A vendégek száma minimum 1 kell legyen!")]
        public int NumberOfGuests { get; set; }

        public enum BookingStatus
        {
            Függő,
            Megerősített,
            Bejelentkezett,
            Kijelentkezett,
            Lemondott
        }

        [Required(ErrorMessage = "A foglalás státuszának megadása kötelező!")]
        public BookingStatus Status { get; set; }

        [Required(ErrorMessage = "A foglalás árának megadása kötelező!")]
        public decimal TotalPrice { get; set; }

        [Required(ErrorMessage = "A foglalás létrehozásának dátuma kötelező!")]
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "A vendég azonosítójának megadása kötelező!")]
        public int GuestId { get; set; }
        public Guest? Guest { get; set; }

        [Required(ErrorMessage = "A szoba azonosítójának megadása kötelező!")]
        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public Review? Review { get; set; }
    }
}
