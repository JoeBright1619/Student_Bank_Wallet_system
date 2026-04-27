using backend.Models;

namespace backend.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(string studentId);
    Task<Student?> GetByEmailAsync(string email);
    Task<bool> ExistsAsync(string studentId);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task SaveChangesAsync();
}
