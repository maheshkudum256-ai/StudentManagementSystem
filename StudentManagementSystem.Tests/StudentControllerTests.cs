using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagementSystem.Controllers;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using Xunit;

namespace StudentManagementSystem.Tests
{
    public class StudentControllerTests
    {
        [Fact]
        public async Task GetStudents_ReturnsOkResult()
        {
            // Arrange
            var mockService = new Mock<IStudentService>();

            mockService.Setup(x => x.GetAllStudents())
                       .ReturnsAsync(new List<Student>
                       {
                       new Student
                       {
                           Id = 1,
                           Name = "Mahesh",
                           Email = "mahesh@gmail.com",
                           Age = 24,
                           Course = "ASP.NET"
                       }
                       });

            var controller = new StudentController(mockService.Object);

            // Act
            var result = await controller.GetStudents();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }
        [Fact]
        public async Task GetStudent_ReturnsStudent_WhenStudentExists()
        {
            var mockService = new Mock<IStudentService>();

            mockService.Setup(x => x.GetStudentById(1))
                       .ReturnsAsync(new Student
                       {
                           Id = 1,
                           Name = "Mahesh",
                           Email = "mahesh@gmail.com",
                           Age = 24,
                           Course = "ASP.NET"
                       });

            var controller = new StudentController(mockService.Object);

            var result = await controller.GetStudent(1);

            Assert.IsType<OkObjectResult>(result);
        }
        [Fact]
        public async Task GetStudent_ReturnsNotFound_WhenStudentDoesNotExist()
        {
            var mockService = new Mock<IStudentService>();

            mockService.Setup(x => x.GetStudentById(100))
                       .ReturnsAsync((Student?)null);

            var controller = new StudentController(mockService.Object);

            var result = await controller.GetStudent(100);

            Assert.IsType<NotFoundResult>(result);
        }
        [Fact]
        public async Task AddStudent_ReturnsOk_WhenStudentIsAdded()
        {
            var mockService = new Mock<IStudentService>();

            var student = new Student
            {
                Id = 1,
                Name = "Mahesh",
                Email = "mahesh@gmail.com",
                Age = 24,
                Course = "ASP.NET"
            };

            mockService.Setup(x => x.AddStudent(student))
                       .ReturnsAsync(student);

            var controller = new StudentController(mockService.Object);

            var result = await controller.AddStudent(student);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateStudent_ReturnsOk_WhenStudentIsUpdated()
        {
            var mockService = new Mock<IStudentService>();

            var student = new Student
            {
                Id = 1,
                Name = "Updated Name",
                Email = "updated@gmail.com",
                Age = 25,
                Course = "C#"
            };

            mockService.Setup(x => x.UpdateStudent(student))
                       .ReturnsAsync(student);

            var controller = new StudentController(mockService.Object);

            var result = await controller.UpdateStudent(1, student);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteStudent_ReturnsOk_WhenStudentIsDeleted()
        {
            var mockService = new Mock<IStudentService>();

            mockService.Setup(x => x.DeleteStudent(1))
                       .ReturnsAsync(true);

            var controller = new StudentController(mockService.Object);

            var result = await controller.DeleteStudent(1);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}