using Bacon_Prueba_Tecnica.Models;

namespace Bacon_Prueba_Tecnica.Interfaces
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(string userId);
        Task AddPokemonToInventoryAsync(string userId, string pokemonId);
    }
}
