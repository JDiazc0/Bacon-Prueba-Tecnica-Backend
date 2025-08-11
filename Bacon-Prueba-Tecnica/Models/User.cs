using MongoDB.Bson.Serialization.Attributes;

namespace Bacon_Prueba_Tecnica.Models
{
    public class User
    {
        [BsonId] // This attribute indicates that this property is the primary key in MongoDB
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)] 
        public string Id { get; set; } = null!;

        [BsonElement("email")]
        public required string Email { get; set; }

        [BsonElement("password")]
        public required string Password { get; set; }

        [BsonElement("username")]
        public required string Username { get; set; }

        [BsonElement("inventory")]
        public List<string> Inventory { get; set; } = [];
    }
}
