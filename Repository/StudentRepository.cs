using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            return await _context.Student.ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.Student.FindAsync(id);
        }

        public async Task<Student> AddStudent(Student student)
        {
            _context.Student.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateStudent(Student student)
        {
            var existing = await _context.Student.FindAsync(student.Id);

            if (existing == null)
                return null;

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            existing.Course = student.Course;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteStudent(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
                return false;

            _context.Student.Remove(student);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}