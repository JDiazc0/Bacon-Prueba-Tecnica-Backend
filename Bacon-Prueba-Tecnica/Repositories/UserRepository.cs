using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using MongoDB.Driver;

namespace Bacon_Prueba_Tecnica.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(IMongoDatabase database)
        {
            _users = database.GetCollection<User>("users");
        }

        public async Task CreateUserAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _users.Find(u => u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByIdAsync(string userId)
        {
            return await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
        }

        public async Task AddPokemonToInventoryAsync(string userId, string pokemonId)
        {
            var update = Builders<User>.Update.Push(u => u.Inventory, pokemonId);
            await _users.UpdateOneAsync(u => u.Id == userId, update);
        }
    }
}
