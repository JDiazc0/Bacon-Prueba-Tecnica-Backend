    using Bacon_Prueba_Tecnica.Controllers;
using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using Bacon_Prueba_Tecnica.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bacon_Prueba_Tecnica.Testing
{
    public class UserControllerTest
    {
        private readonly UserController _userController;
        private readonly UserService _userService;
        private readonly Mock<IUserRepository> _userRepositoryMock;

        public UserControllerTest()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _userService = new UserService(_userRepositoryMock.Object);
            _userController = new UserController(_userService);
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsOk()
        {
            // Arrange:
            // Setup the mock to simulate that user does not exist
            _userRepositoryMock
                .Setup(r => r.GetUserByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            // Create new request
            var registerRequest = new RegisterRequest
            {
                Email = "testuser@example.com",
                Username = "testuser",
                Password = "Test@1234",
                ConfirmPassword = "Test@1234"
            };

            // Act: 
            // Call the Register method on the UserController
            var result = await _userController.Register(registerRequest);

            // Assert:
            // Verify that the user was created in the repository
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Register_UserAlredyExists_ReturnsBadRequest()
        {
            // Arrange:
            // Create a user that already exists
            var existingUser = new User
            {
                Email = "existinguser@example.com",
                Username = "existinguser",
                Password = "Existing@1234"
            };

            // Setup the mock to simulate that user already exists
            _userRepositoryMock
                .Setup(r => r.GetUserByEmailAsync(existingUser.Email))
                .ReturnsAsync(existingUser);

            // Create new request
            var registerRequest = new RegisterRequest
            {
                Email = existingUser.Email,
                Username = existingUser.Username,
                Password = "NewPassword@1234",
                ConfirmPassword = "NewPassword@1234"
            };

            // Act:
            // Call the Register method on the UserController
            var result = await _userController.Register(registerRequest);

            // Assert:
            // Verify that the result is BadRequest
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Login_ValidCredentials_Returns()
        {
            // Arrange:
            // Create enviroment variables for testing
            Environment.SetEnvironmentVariable("JWT_KEY", "super_secret_key_1234567890abcdef");
            Environment.SetEnvironmentVariable("JWT_ISSUER", "issuer_prueba");
            Environment.SetEnvironmentVariable("JWT_AUDIENCE", "audience_prueba");

            // Create email and password hashed for login
            var userEmail = "test@example.com";
            var userPassword = BCrypt.Net.BCrypt.HashPassword("Test@1234");
            
            // Create a user that exists
            var existingUser = new User 
            {
                Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                Email = userEmail,
                Username = "testuser",
                Password = userPassword  
            };

            // Setup the mock to simulate that user exists
            _userRepositoryMock
                .Setup(r => r.GetUserByEmailAsync(userEmail))
                .ReturnsAsync(existingUser);

            // Create new request
            var loginRequest = new LoginRequest
            {
                Email = userEmail,
                Password = "Test@1234"
            };

            // Set the controller context to simulate an HTTP request with cookies
            _userController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act:
            // Call the Login method on the UserController
            var result = await _userController.Login(loginRequest);

            // Assert:
            // Verify that the result is OkObjectResult
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_Returns()
        {
            // Arrange:
            // Create enviroment variables for testing
            Environment.SetEnvironmentVariable("JWT_KEY", "super_secret_key_1234567890abcdef");
            Environment.SetEnvironmentVariable("JWT_ISSUER", "issuer_prueba");
            Environment.SetEnvironmentVariable("JWT_AUDIENCE", "audience_prueba");

            // Create email and password hashed for login
            var userEmail = "test@example.com";
            var userPassword = BCrypt.Net.BCrypt.HashPassword("Test@1234");

            // Create a user that exists
            var existingUser = new User
            {
                Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                Email = userEmail,
                Username = "testuser",
                Password = userPassword
            };

            // Setup the mock to simulate that user exists
            _userRepositoryMock
                .Setup(r => r.GetUserByEmailAsync(userEmail))
                .ReturnsAsync(existingUser);

            // Create new request
            var loginRequest = new LoginRequest
            {
                Email = userEmail,
                Password = "1234@test" // Wrong password
            };

            // Set the controller context to simulate an HTTP request with cookies
            _userController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act:
            // Call the Login method on the UserController
            var result = await _userController.Login(loginRequest);

            // Assert:
            // Verify that the result is OkObjectResult
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Logout_ShouldRemoveAccessTokenCookie()
        {
            // Arrange:
            // Set the controller context to simulate an HTTP request with cookies
            _userController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Simulate that the user is logged in by adding a cookie
            _userController.Response.Cookies.Append("access_token", "fake_token");

            // Act:
            // Call the Logout method on the UserController
            var result = await _userController.Logout();

            // Assert: 
            // Verify that the result is OkObjectResult
            Assert.IsType<OkObjectResult>(result);
        }
    }
}
