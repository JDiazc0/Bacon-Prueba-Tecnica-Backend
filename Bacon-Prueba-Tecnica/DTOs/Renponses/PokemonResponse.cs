using System.Text.Json;

namespace Bacon_Prueba_Tecnica.DTOs.Renponses
{
    public class PokemonResponse
    {
        public int PokemonId { get; set; } // This is the id of the pokemon in Pokedex (PokeAPI)
        public string Name { get; set; } = string.Empty;
        public JsonElement Data { get; set; } // This is the data of the pokemon in PokeAPI
    }
}
