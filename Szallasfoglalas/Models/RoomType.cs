using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalas.Models
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A szoba típus nevének megadása kötelező!")]
        [StringLength(50, ErrorMessage = "A szoba típus neve maximum 50 karakter hosszú lehet!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "A szoba típus kapacitásának megadása kötelező!")]
        [Range(1, 10, ErrorMessage = "A szoba típus kapacitása minimum 1 és maximum 10 lehet!")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "A szoba típus árának megadása kötelező!")]
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();

    }
}
