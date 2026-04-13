using System.ComponentModel.DataAnnotations;

namespace CisApi.DTOs.Requests;

public class CreateIdeaRequest
{
    [Required(ErrorMessage = "The content of the idea is mandatory.")]
    [MinLength(10, ErrorMessage = "The idea must be at least 10 characters long.")]
    public string Content { get; set; } = string.Empty;
}