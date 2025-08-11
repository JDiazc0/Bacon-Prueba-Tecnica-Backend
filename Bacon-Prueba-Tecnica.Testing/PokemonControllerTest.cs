using Bacon_Prueba_Tecnica.Controllers;
using Bacon_Prueba_Tecnica.DTOs.Renponses;
using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using Bacon_Prueba_Tecnica.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Moq;
using Moq.Protected;
using System.Net;
using System.Security.Claims;
namespace Bacon_Prueba_Tecnica.Testing
{
    public class PokemonControllerTest
    {
        private readonly PokemonController _pokemonController;
        private readonly PokemonService _pokemonService;
        private readonly Mock<IPokemonRepository> _pokemonRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;

        public PokemonControllerTest()
        {
            // Initialize mocks for dependencies
            _pokemonRepositoryMock = new Mock<IPokemonRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();

            // Setup the mock with a simulated response for the HTTP client PokeAPI
            var fakeApiResponse = @"{""id"":25, ""name"": ""pichu"" }";
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(fakeApiResponse)
                })
                .Verifiable();

            var mockHttpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("https://pokeapi.co/api/v2/")
            };

            // Setup the IHttpClientFactory to return the mock HttpClient
            _httpClientFactoryMock
                .Setup(factory => factory.CreateClient("PokeAPI"))
                .Returns(mockHttpClient);

            // Initialize the service and controller with the mocked dependencies
            _pokemonService = new PokemonService(_pokemonRepositoryMock.Object, 
                _userRepositoryMock.Object, 
                _httpClientFactoryMock.Object);
            _pokemonController = new PokemonController(_pokemonService);

            

        }

        [Fact]
        public async Task AddPokemon_ValidRequest_ReturnsOk()
        {
            // Arrange:
            // Simulated user authenticated
            var userId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }, "mock"));

            _pokemonController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claims }
            };

            // Simulated that the user exists
            _userRepositoryMock
                .Setup(r => r.GetUserByIdAsync(userId))
                .ReturnsAsync(new User
                {
                    Id = userId,
                    Email = "test@example.com",
                    Username = "testuser",
                    Password = "Test@1234",
                    Inventory = new List<string>()
                });

            // Simulated that the pokemon is created successfully
            _pokemonRepositoryMock
                .Setup(r => r.CreatePokemonAsync(It.IsAny<Pokemon>()))
                .Returns(Task.CompletedTask);

            // Simulated that the pokemon is added to the user's inventory
            _userRepositoryMock
                .Setup(r => r.AddPokemonToInventoryAsync(userId, It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Create a valid request
            var request = new AddPokemonRequest
            {
                PokemonName = "pichu"
            };

            // Act:
            // Call the AddPokemon method on the PokemonController
            var result = await _pokemonController.AddPokemon(request);

            // Assert:
            // Verify that the result is Ok
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task AddPokemon_UnauthorizedUser_ReturnsUnauthorized()
        {
            // Arrange:
            // Simulated aunauthorized entry 
            _pokemonController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var request = new AddPokemonRequest
            {
                PokemonName = "pichu"
            };

            // Act:
            // Call the AddPokemon method on the PokemonController
            var result = await _pokemonController.AddPokemon(request);

            // Assert:
            // Verify that the result is Unauthorized
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task GetInventory_ValidUser_ReturnsOk()
        {
            // Arrange:
            // Simulated user authenticated
            var userId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            var pokemonId1 = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            var pokemonId2 = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            var claims = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }, "mock"));

            _pokemonController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claims }
            };

            // Simulated that the user exists
            var user = new User
            {
                Id = userId,
                Email = "test@example.com",
                Username = "testuser",
                Password = "Test@1234",
                Inventory = new List<string> { pokemonId1, pokemonId2 }
            };

            _userRepositoryMock
                .Setup(r => r.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            // Simulated pokemons in the inventory
            var mockedPokemons = new List<Pokemon>
            {
                new Pokemon
                {
                    Id = pokemonId1,
                    PokemonId = 172,
                    Name = "pichu",
                    Data = new BsonDocument { { "id", 25 }, { "name", "pichu" } }
                },
                new Pokemon
                {
                    Id = pokemonId2,
                    PokemonId = 4,
                    Name = "charmander",
                    Data = new BsonDocument { { "id", 4 }, { "name", "charmander" } }
                }
            };

            _pokemonRepositoryMock
                .Setup(r => r.GetPokemonsByIdAsync(user.Inventory))  
                .ReturnsAsync(mockedPokemons);

            // Act:
            // Get inventory from controller
            var result = await _pokemonController.GetInventory();

            // Assert:
            // Verify if result is ok
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetInventory_UnauthorizedUser_ReturnsUnauthorized()
        {
            // Arrange:
            // Sin usuario autenticado
            _pokemonController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act:
            // Call the GetInventory method on the PokemonController
            var result = await _pokemonController.GetInventory();

            // Assert:
            // Verify that the result is Unauthorized
            Assert.IsType<UnauthorizedObjectResult>(result);
         }

    }


}
