using System.ComponentModel.DataAnnotations;

namespace backend.DTOs.Auth;

public class LoginRequest
{
    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    public string Pin { get; set; } = string.Empty;
}
