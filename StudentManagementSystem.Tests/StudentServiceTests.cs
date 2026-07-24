using Moq;
using Xunit;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repository;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Tests
{
    public class StudentServiceTests
    {
        [Fact]
        public async Task GetStudentById_ReturnStudent_WhenStudentExists()
        {
            // Arrange
            var repository = new Mock<IStudentRepository>();

            repository.Setup(x => x.GetStudentById(1))
                .ReturnsAsync(new Student
                {
                    Id = 1,
                    Name = "Mahesh",
                    Email = "mahesh@gmail.com",
                    Age = 24,
                    Course = "ASP.NET"
                });

            var service = new StudentService(repository.Object);

            // Act
            var result = await service.GetStudentById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Mahesh", result.Name);
            Assert.Equal("mahesh@gmail.com", result.Email);
        }
        [Fact]
        public async Task GetStudentById_ReturnNull_WhenStudentNotFound()
        {
            // Arrange
            var repository = new Mock<IStudentRepository>();

            repository.Setup(x => x.GetStudentById(100))
                      .ReturnsAsync((Student)null);

            var service = new StudentService(repository.Object);

            // Act
            var result = await service.GetStudentById(100);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task AddStudent_ShouldReturnStudent()
        {
            var repository = new Mock<IStudentRepository>();

            var student = new Student
            {
                Id = 1,
                Name = "Mahesh",
                Email = "mahesh@gmail.com",
                Age = 24,
                Course = "ASP.NET"
            };

            repository.Setup(x => x.AddStudent(student))
                      .ReturnsAsync(student);

            var service = new StudentService(repository.Object);

            var result = await service.AddStudent(student);

            Assert.NotNull(result);
            Assert.Equal("Mahesh", result.Name);
        }
        [Fact]
        public async Task DeleteStudent_ShouldReturnTrue()
        {
            var repository = new Mock<IStudentRepository>();

            repository.Setup(x => x.DeleteStudent(1))
                      .ReturnsAsync(true);

            var service = new StudentService(repository.Object);

            var result = await service.DeleteStudent(1);

            Assert.True(result);
        }
        [Fact]
        public async Task UpdateStudent_ShouldReturnUpdatedStudent()
        {
            var repository = new Mock<IStudentRepository>();

            var student = new Student
            {
                Id = 1,
                Name = "Updated Name",
                Email = "updated@gmail.com",
                Age = 25,
                Course = "C#"
            };

            repository.Setup(x => x.UpdateStudent(student))
                      .ReturnsAsync(student);

            var service = new StudentService(repository.Object);

            var result = await service.UpdateStudent(student);

            Assert.NotNull(result);
            Assert.Equal("Updated Name", result.Name);
        }
    }
}