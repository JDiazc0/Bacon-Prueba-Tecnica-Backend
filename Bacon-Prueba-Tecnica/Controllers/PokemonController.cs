using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bacon_Prueba_Tecnica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly PokemonService _pokemonService;

        public PokemonController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        // Post: api/pokemon/add
        // Add a new Pokemon to the user's inventory
        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddPokemon([FromBody] AddPokemonRequest request)
        {
            // Get userId by JWT
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated"); // return if user is unauthorized
            }

            var result = await _pokemonService.AddPokemonAsync(userId, request);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        // Get: api/pokemon/inventory
        // Get the user's Pokemon inventory
        [Authorize]
        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventory()
        {
            // Get userId by JWT
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated"); // return if user is unauthorized
            }

            var result = await _pokemonService.GetInventoryAsync(userId);

            if (!result.Success)
            {
                return BadRequest("Error retrieving inventory");
            }

            return Ok(result.Data);
        }
    }
}
