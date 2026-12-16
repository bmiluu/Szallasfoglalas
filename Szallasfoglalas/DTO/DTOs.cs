using Microsoft.AspNetCore.Mvc;
using Szallasfoglalas.Models;
using static Szallasfoglalas.Models.Booking;

namespace Szallasfoglalas.DTO
{
    public class DTOs
    {
        [ModelMetadataType(typeof(Guest))]
        public class GuestCreateDTO
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
        }

        public class GuestUpdateDTO : GuestCreateDTO { }


        [ModelMetadataType(typeof(Room))]
        public class RoomCreateDTO
        {
            public int Number { get; set; }
            public int Floor { get; set; }
            public bool IsActive { get; set; }
            public int RoomTypeId { get; set; }
        }

        public class RoomUpdateDTO : RoomCreateDTO { }

        [ModelMetadataType(typeof(RoomType))]
        public class RoomTypeCreateDTO
        {
            public string Name { get; set; }
            public int Capacity { get; set; }
            public decimal PricePerNight { get; set; }
            public string? Description { get; set; }
        }

        public class RoomTypeUpdateDTO : RoomTypeCreateDTO { }

        [ModelMetadataType(typeof(Booking))]
        public class BookingCreateDTO
        {
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public int NumberOfGuests { get; set; }
            public int GuestId { get; set; }
            public int RoomId { get; set; }
        }

        public class BookingUpdateDTO : BookingCreateDTO { }

        public class ChangeBookingStatusDTO
        {
            public Booking.BookingStatus Status { get; set; }
        }

        [ModelMetadataType(typeof(Review))]
        public class ReviewCreateDTO
        {
            public int Rating { get; set; }
            public string Comment { get; set; }
            public int BookingId { get; set; }
        }

        public class ReviewUpdateDTO : ReviewCreateDTO { }

        public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

        public record BookingDTO(
            int Id,
            int GuestId,
            string GuestName,
            int RoomId,
            int RoomNumber,
            DateTime CheckIn,
            DateTime CheckOut,
            int NumberOfGuests,
            BookingStatus Status,
            decimal TotalPrice,
            DateTime CreatedAt
        );

        public record GuestDTO(int Id, string Name, string Email, string? Phone, DateTime RegisteredAt);
        public record ReviewDTO(int Id, int BookingId, int Rating, string? Comment, DateTime CreatedAt);

        public record RoomDTO(
            int Id,
            int Number,
            int Floor,
            int RoomTypeId,
            string RoomTypeName,
            int Capacity,
            decimal PricePerNight,
            bool IsActive
        );

        public record RoomTypeDTO(
            int Id,
            string Name,
            int Capacity,
            decimal PricePerNight,
            string? Description
        );

    }
}
