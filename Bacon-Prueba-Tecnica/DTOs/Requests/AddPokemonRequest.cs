using System.ComponentModel.DataAnnotations;

namespace Bacon_Prueba_Tecnica.DTOs.Requests
{
    public class AddPokemonRequest
    {
        [Required]
        public string PokemonName { get; set; } = string.Empty;
    }
}
