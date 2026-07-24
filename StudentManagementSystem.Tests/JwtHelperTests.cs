using Microsoft.Extensions.Configuration;
using Moq;
using StudentManagementSystem.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace StudentManagementSystem.Tests
{
    public class JwtHelperTests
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
        public void GenerateToken_ReturnsToken()
        {
            // Arrange
            var jwtHelper = CreateJwtHelper();

            // Act
            var token = jwtHelper.GenerateToken("admin");

            // Assert
            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token));
        }

        [Fact]
        public void GenerateToken_ReturnsValidJwtToken()
        {
            // Arrange
            var jwtHelper = CreateJwtHelper();

            // Act
            var token = jwtHelper.GenerateToken("admin");

            // Assert
            var handler = new JwtSecurityTokenHandler();

            Assert.True(handler.CanReadToken(token));
        }

        [Fact]
        public void GenerateToken_ContainsUsernameClaim()
        {
            // Arrange
            var jwtHelper = CreateJwtHelper();

            // Act
            var token = jwtHelper.GenerateToken("admin");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Assert
            var claim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);

            Assert.NotNull(claim);
            Assert.Equal("admin", claim.Value);
        }

        [Fact]
        public void GenerateToken_HasExpiration()
        {
            // Arrange
            var jwtHelper = CreateJwtHelper();

            // Act
            var token = jwtHelper.GenerateToken("admin");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Assert
            Assert.True(jwtToken.ValidTo > DateTime.UtcNow);
        }
    }
}