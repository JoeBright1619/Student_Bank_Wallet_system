using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using backend.Repositories.Interfaces;

namespace backend.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public StudentRepository(AppDbContext db) => _db = db;

    public async Task<Student?> GetByIdAsync(string studentId) =>
        await _db.Students.Include(s => s.Wallet).FirstOrDefaultAsync(s => s.StudentId == studentId);

    public async Task<Student?> GetByEmailAsync(string email) =>
        await _db.Students.FirstOrDefaultAsync(s => s.Email == email);

    public async Task<bool> ExistsAsync(string studentId) =>
        await _db.Students.AnyAsync(s => s.StudentId == studentId);

    public async Task AddAsync(Student student) =>
        await _db.Students.AddAsync(student);

    public Task UpdateAsync(Student student)
    {
        _db.Students.Update(student);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync() =>
        await _db.SaveChangesAsync();
}
