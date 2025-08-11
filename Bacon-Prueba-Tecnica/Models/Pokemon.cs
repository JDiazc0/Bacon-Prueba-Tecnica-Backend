using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Bacon_Prueba_Tecnica.Models
{
    public class Pokemon
    {
        [BsonId] // This attribute indicates that this property is the primary key in MongoDB
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("pokemonId")] // This attribute corresponds to the id in pokedex (PokeAPI)
        public required int PokemonId { get; set; }

        [BsonElement("name")]
        public required string Name { get; set; }

        [BsonElement("data")]
        public BsonDocument Data { get; set; } = new BsonDocument(); // Data about the pokemon
    }
}
