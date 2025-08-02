using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DisasterMgmtSystem.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("Username")]
        public string Username { get; set; }

        [BsonElement("Email")]
        public string Email { get; set; }

        [BsonElement("Password")]
        public string Password { get; set; }

        [BsonElement("Location")]
        public string Location { get; set; } // Stores "latitude,longitude"

        [BsonElement("Role")]  // ✅ Add this line
        public string Role { get; set; } = "User";

        public string PhoneNumber { get; set; }

    }
}
