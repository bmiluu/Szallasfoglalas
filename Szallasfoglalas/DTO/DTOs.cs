using Microsoft.AspNetCore.Mvc;
using Szallasfoglalas.Models;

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

    }
}
