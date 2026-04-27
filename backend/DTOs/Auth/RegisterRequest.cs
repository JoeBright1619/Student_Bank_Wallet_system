using System.ComponentModel.DataAnnotations;

namespace backend.DTOs.Auth;

public class RegisterRequest
{
    [Required, MaxLength(20)]
    public string StudentId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(4, MinimumLength = 4)]
    public string Pin { get; set; } = string.Empty;
}
