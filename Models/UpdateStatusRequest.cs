using System.ComponentModel.DataAnnotations;

namespace JobFit.Models;


public class UpdateStatusRequest
{
    [Required]
    public JobStatus? Status { get; set; }
}