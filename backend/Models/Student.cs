using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Student
{
    [Key]
    public string StudentId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PinHash { get; set; } = string.Empty;

    public int FailedAttempts { get; set; } = 0;

    public bool IsLocked { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Wallet? Wallet { get; set; }
}
