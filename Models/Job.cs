namespace JobFit.Models;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string? Url { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Saved;
}