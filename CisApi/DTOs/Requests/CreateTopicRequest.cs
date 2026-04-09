using System.ComponentModel.DataAnnotations;
namespace CisApi.DTOs;

public class CreateTopicRequest
{
	
	[Required(ErrorMessage = "Title is Required")]
    public string Title { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;
}