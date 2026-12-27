namespace JobFit.Models;

public class HimalayasResponse
{
    public List<HimalayasJob> Jobs { get; set; } = new();
}

public class HimalayasJob
{
    public string Title { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string ApplicationLink { get; set; } = "";
}