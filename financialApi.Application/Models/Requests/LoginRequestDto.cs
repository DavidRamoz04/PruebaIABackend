using System.ComponentModel.DataAnnotations;

namespace financialApi.Application.Models.Requests;

public class LoginRequestDto
{
    [Required]
    [MaxLength(255)]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}
