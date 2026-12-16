using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalas.Models
{
    public class Room
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "A szoba szám megadása kötelező!")]
        public int Number { get; set; }
        [Required(ErrorMessage = "A szint megadása kötelező!")]
        public int Floor { get; set; }
        [Required(ErrorMessage = "A szoba elérhetőségének megadása kötelező!")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "A szoba típusának megadása kötelező!")]
        public int RoomTypeId { get; set; }

        public RoomType? RoomType { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    }
}
