using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace DisasterMgmtSystem.Models
{
    public class Volunteer
    {
        public int VolunteerId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        public string PhoneNumber { get; set; } // 📞 Add this

        public string Location { get; set; } // 📍 Add this

        public DateTime RegisteredOn { get; set; }
    }
}
