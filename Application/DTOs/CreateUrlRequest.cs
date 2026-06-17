using System.ComponentModel.DataAnnotations;

namespace Shortly.Application.DTOs;

public class CreateUrlRequest
{
    [Required]
    [Url]
    public string Url { get; set; } = string.Empty;
}
