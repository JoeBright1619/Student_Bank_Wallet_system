using backend.DTOs.Auth;
using backend.Helpers;
using backend.Models;
using backend.Repositories.Interfaces;
using backend.Services.Interfaces;

namespace backend.Services;

public class AuthService : IAuthService
{
    private readonly IStudentRepository _students;
    private readonly IWalletRepository _wallets;
    private readonly JwtHelper _jwt;

    public AuthService(IStudentRepository students, IWalletRepository wallets, JwtHelper jwt)
    {
        _students = students;
        _wallets = wallets;
        _jwt = jwt;
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _students.ExistsAsync(request.StudentId))
            throw new InvalidOperationException("Student ID is already registered.");

        if (await _students.GetByEmailAsync(request.Email) is not null)
            throw new InvalidOperationException("Email address is already in use.");

        var student = new Student
        {
            StudentId = request.StudentId,
            Name = request.Name,
            Email = request.Email,
            PinHash = PinHasher.Hash(request.Pin)
        };

        var wallet = new Wallet { StudentId = request.StudentId };

        await _students.AddAsync(student);
        await _wallets.AddAsync(wallet);
        await _students.SaveChangesAsync();

        return BuildLoginResponse(student);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var student = await _students.GetByIdAsync(request.StudentId)
            ?? throw new KeyNotFoundException("Student not found.");

        if (student.IsLocked)
            throw new InvalidOperationException("Account is locked after too many failed attempts.");

        if (!PinHasher.Verify(request.Pin, student.PinHash))
        {
            student.FailedAttempts++;
            if (student.FailedAttempts >= 3)
                student.IsLocked = true;

            await _students.UpdateAsync(student);
            await _students.SaveChangesAsync();

            throw new UnauthorizedAccessException(
                student.IsLocked
                    ? "Account locked after 3 failed attempts."
                    : "Invalid PIN.");
        }

        student.FailedAttempts = 0;
        await _students.UpdateAsync(student);
        await _students.SaveChangesAsync();

        return BuildLoginResponse(student);
    }

    private LoginResponse BuildLoginResponse(Student student) => new()
    {
        Token = _jwt.GenerateToken(student.StudentId, student.Name),
        ExpiresAt = _jwt.GetExpiry(),
        StudentId = student.StudentId,
        Name = student.Name
    };
}
