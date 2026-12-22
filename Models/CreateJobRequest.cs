using System.ComponentModel.DataAnnotations;

namespace JobFit.Models;


public class CreateJobRequest
{
    [Required]  
    public string Title { get; set; } = "";

    [Required]
    public string Company { get; set; } = "";

    public string? Url { get; set; }
}