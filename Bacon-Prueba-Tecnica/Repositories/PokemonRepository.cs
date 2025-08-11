using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using MongoDB.Driver;

namespace Bacon_Prueba_Tecnica.Repositories
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly IMongoCollection<Pokemon> _pokemons;

        public PokemonRepository(IMongoDatabase database)
        {
            _pokemons = database.GetCollection<Pokemon>("pokemons");
        }

        public async Task CreatePokemonAsync(Pokemon pokemon)
        {
            await _pokemons.InsertOneAsync(pokemon);
        }

        public async Task<Pokemon?> GetPokemonByIdAsync(string pokemonId)
        {
            return await _pokemons.Find(p => p.Id == pokemonId).FirstOrDefaultAsync();
        }

        public async Task<List<Pokemon>> GetPokemonsByIdAsync(List<string> pokemonIds)
        {
            return await _pokemons.Find(p => pokemonIds.Contains(p.Id)).ToListAsync();
        }
    }
}
