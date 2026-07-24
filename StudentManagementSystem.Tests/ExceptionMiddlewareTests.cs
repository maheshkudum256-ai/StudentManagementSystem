using Microsoft.AspNetCore.Http;
using StudentManagementSystem.Middleware;
using System.Text;
using Xunit;

namespace StudentManagementSystem.Tests
{
    public class ExceptionMiddlewareTests
    {
        [Fact]
        public async Task Invoke_WhenNoException_ResponseStatusCodeShouldNotBe500()
        {
            // Arrange
            var context = new DefaultHttpContext();

            RequestDelegate next = (HttpContext ctx) =>
            {
                ctx.Response.StatusCode = StatusCodes.Status200OK;
                return Task.CompletedTask;
            };

            var middleware = new ExceptionMiddleware(next);

            // Act
            await middleware.Invoke(context);

            // Assert
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        }

        [Fact]
        public async Task Invoke_WhenExceptionOccurs_ReturnsStatus500()
        {
            // Arrange
            var context = new DefaultHttpContext();

            context.Response.Body = new MemoryStream();

            RequestDelegate next = (HttpContext ctx) =>
            {
                throw new Exception("Test Exception");
            };

            var middleware = new ExceptionMiddleware(next);

            // Act
            await middleware.Invoke(context);

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError,
                         context.Response.StatusCode);
        }

        [Fact]
        public async Task Invoke_WhenExceptionOccurs_ReturnsApplicationJson()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            RequestDelegate next = (HttpContext ctx) =>
            {
                throw new Exception("Test Exception");
            };

            var middleware = new ExceptionMiddleware(next);

            // Act
            await middleware.Invoke(context);

            // Assert
            Assert.StartsWith("application/json", context.Response.ContentType);
        }

        [Fact]
        public async Task Invoke_WhenExceptionOccurs_ReturnsExceptionMessage()
        {
            // Arrange
            var context = new DefaultHttpContext();

            context.Response.Body = new MemoryStream();

            RequestDelegate next = (HttpContext ctx) =>
            {
                throw new Exception("Something went wrong");
            };

            var middleware = new ExceptionMiddleware(next);

            // Act
            await middleware.Invoke(context);

            // Read response body
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            var response = await new StreamReader(context.Response.Body)
                                .ReadToEndAsync();

            // Assert
            Assert.Contains("Something went wrong", response);
        }

        [Fact]
        public async Task Invoke_WhenExceptionOccurs_ResponseBodyIsNotEmpty()
        {
            // Arrange
            var context = new DefaultHttpContext();

            context.Response.Body = new MemoryStream();

            RequestDelegate next = (HttpContext ctx) =>
            {
                throw new Exception("Database Error");
            };

            var middleware = new ExceptionMiddleware(next);

            // Act
            await middleware.Invoke(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);

            var response = await new StreamReader(context.Response.Body)
                                .ReadToEndAsync();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(response));
        }
    }
}