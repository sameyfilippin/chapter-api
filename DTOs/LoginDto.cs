using System.ComponentModel.DataAnnotations;

namespace Chapter.API.DTOs;

public class LoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string Senha { get; set; } = string.Empty;
}
