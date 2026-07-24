using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using StudentManagementSystem.Controllers;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Models;
using Xunit;

namespace StudentManagementSystem.Tests
{
    public class AuthControllerTests
    {
        private JwtHelper CreateJwtHelper()
        {
            var configuration = new Mock<IConfiguration>();

            configuration.Setup(x => x["Jwt:Key"])
                .Returns("ThisIsMyVeryLongSecretKeyForJwtAuthentication12345678901234567890");

            configuration.Setup(x => x["Jwt:Issuer"])
                .Returns("StudentManagementSystem");

            configuration.Setup(x => x["Jwt:Audience"])
                .Returns("StudentManagementSystem");

            return new JwtHelper(configuration.Object);
        }

        [Fact]
        public void Login_WithValidCredentials_ReturnsOkResult()
        {
            // Arrange
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var login = new LoginModel
            {
                Username = "admin",
                Password = "admin123"
            };

            // Act
            var result = controller.Login(login);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void Login_WithInvalidUsername_ReturnsUnauthorized()
        {
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var login = new LoginModel
            {
                Username = "wronguser",
                Password = "admin123"
            };

            var result = controller.Login(login);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public void Login_WithInvalidPassword_ReturnsUnauthorized()
        {
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var login = new LoginModel
            {
                Username = "admin",
                Password = "wrongpassword"
            };

            var result = controller.Login(login);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public void Login_WithEmptyUsername_ReturnsBadRequest()
        {
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var login = new LoginModel
            {
                Username = "",
                Password = "admin123"
            };

            var result = controller.Login(login);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Login_WithEmptyPassword_ReturnsBadRequest()
        {
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var login = new LoginModel
            {
                Username = "admin",
                Password = ""
            };

            var result = controller.Login(login);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Login_WithNullModel_ReturnsBadRequest()
        {
            var jwtHelper = CreateJwtHelper();

            var controller = new AuthController(jwtHelper);

            var result = controller.Login(null);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}