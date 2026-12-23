using System.Text.Json.Serialization;

namespace JobFit.Models;


public class GreenhouseResponse
{
    public List<GreenhouseJob> Jobs { get; set; } = new();
}

public class GreenhouseJob
{
    public string Title { get; set; } = "";

    [JsonPropertyName("absolute_url")] 
    public string Url { get; set; } = "";
}