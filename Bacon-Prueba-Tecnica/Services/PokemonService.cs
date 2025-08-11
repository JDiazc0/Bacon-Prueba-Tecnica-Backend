using Bacon_Prueba_Tecnica.DTOs.Renponses;
using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using MongoDB.Bson;
using System.Text.Json;

namespace Bacon_Prueba_Tecnica.Services
{
    public class PokemonService
    {
        private readonly IPokemonRepository _pokemonRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHttpClientFactory _httpClientFactory;

        public PokemonService(IPokemonRepository pokemonRepository, IUserRepository userRepository, IHttpClientFactory httpClientFactory)
        {
            _pokemonRepository = pokemonRepository;
            _userRepository = userRepository;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ServiceResult<PokemonResponse>> AddPokemonAsync(string userId, AddPokemonRequest request)
        {
            // Verify if the user exists
            var user = await _userRepository.GetUserByIdAsync(userId);

            // If user does not exist, return error response
            if (user == null)
            {
                return ServiceResult<PokemonResponse>.Error("User not found.");
            }

            // Create client to call PokeAPI
            var client = _httpClientFactory.CreateClient("PokeAPI");
            HttpResponseMessage resp;

            // Call PokeAPI to get the Pokemon data
            try
            {
                resp = await client.GetAsync($"pokemon/{request.PokemonName}");
            }
            catch (HttpRequestException ex)
            {
                return ServiceResult<PokemonResponse>.Error($"Error calling PokeAPI: {ex.Message}");
            }

            if(!resp.IsSuccessStatusCode)
            {
                return ServiceResult<PokemonResponse>.Error($"PokeAPI returned error: {resp.ReasonPhrase}");
            }

            var pokemonData = await resp.Content.ReadAsStringAsync();

            // Parse the response to get the Pokemon ID 
            int pokemonId;

            try
            {
                using var doc = JsonDocument.Parse(pokemonData);
                pokemonId = doc.RootElement.GetProperty("id").GetInt32();
            }
            catch
            {
                return ServiceResult<PokemonResponse>.Error("Invalid Response from API");
            }

            // Create a new Pokemon object
            var pokemon = new Pokemon
            {
                PokemonId = pokemonId,
                Name = request.PokemonName,
                Data = BsonDocument.Parse(pokemonData) // Store the entire JSON response as a BsonDocument
            };

            // Save the Pokemon to the database
            await _pokemonRepository.CreatePokemonAsync(pokemon);

            // Add pokemon to user's inventory
            await _userRepository.AddPokemonToInventoryAsync(user.Id, pokemon.Id);


            var response = new PokemonResponse
            {
                PokemonId = pokemon.PokemonId, 
                Name = pokemon.Name,
                Data = JsonDocument.Parse(pokemonData).RootElement // Return the data as JsonElement
            };

            return ServiceResult<PokemonResponse>.Ok(response, "Pokemon Added Succesfully");
        }

        public async Task<ServiceResult<List<PokemonResponse>>> GetInventoryAsync(string userId)
        {
            // Verify if the user exists
            var user = await _userRepository.GetUserByIdAsync(userId);

            // If user does not exist, return error response
            if (user == null)
            {
                return ServiceResult<List<PokemonResponse>>.Error("User not found.");
            }

            // Return empty list if user does'nt have pokemons
            if (user.Inventory == null || user.Inventory.Count == 0)
            {
                return ServiceResult<List<PokemonResponse>>.Ok(new List<PokemonResponse>());
            }

            var pokemons = await _pokemonRepository.GetPokemonsByIdAsync(user.Inventory);

            var list = pokemons.Select(p =>
            {
                var json = p.Data.ToJson();
                var element = JsonSerializer.Deserialize<JsonElement>(json);
                return new PokemonResponse
                {
                    PokemonId = p.PokemonId,
                    Name = p.Name,
                    Data = element
                };
            }).ToList();

            return ServiceResult<List<PokemonResponse>>.Ok(list, "Pokemons from user");
        }
    }
}
