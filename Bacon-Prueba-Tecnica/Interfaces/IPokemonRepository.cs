using Bacon_Prueba_Tecnica.Models;

namespace Bacon_Prueba_Tecnica.Interfaces
{
    public interface IPokemonRepository
    {
        Task CreatePokemonAsync(Pokemon pokemon);
        Task<Pokemon?> GetPokemonByIdAsync(string pokemonId);
        Task<List<Pokemon>> GetPokemonsByIdAsync(List<string> pokemonIds);
    }
}
