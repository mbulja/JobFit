using JobFit.Data;
using JobFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobFit.Controllers;

[ApiController]
[Route("jobs")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly HttpClient _http;

    public JobsController(AppDbContext db, HttpClient http)
    {
        _db = db;
        _http = http;
    }

    // GET /jobs?search=junior - returns all jobs, optionally filtered by title
    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetAll(string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            List<Job> allJobs = await _db.Jobs.ToListAsync();
            return Ok(allJobs);
        }

        List<Job> matchingJobs = await _db.Jobs
            .Where(j => j.Title.Contains(search))
            .ToListAsync();

        return Ok(matchingJobs);
    }

    // GET /jobs/{id} - returns a single job
    [HttpGet("{id}")]
    public async Task<ActionResult<Job>> GetById(int id)
    {
        Job? job = await _db.Jobs.FindAsync(id);

        if (job is null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    // POST /jobs - adds a job manually
    [HttpPost]
    public async Task<ActionResult<Job>> Create(CreateJobRequest request)
    {
        Job job = new Job
        {
            Title = request.Title,
            Company = request.Company,
            Url = request.Url
        };

        _db.Jobs.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    // DELETE /jobs/{id} - deletes a job
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        Job? job = await _db.Jobs.FindAsync(id);

        if (job is null)
        {
            return NotFound();
        }

        _db.Jobs.Remove(job);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // POST /jobs/import/{company} - imports jobs from a Greenhouse job board
    [HttpPost("import/{company}")]
    public async Task<ActionResult> Import(string company)
    {
        string address = $"https://boards-api.greenhouse.io/v1/boards/{Uri.EscapeDataString(company)}/jobs";
        HttpResponseMessage response = await _http.GetAsync(address);

        if (!response.IsSuccessStatusCode)
        {
            return NotFound($"Could not load jobs for '{company}'.");
        }

        GreenhouseResponse? data = await response.Content.ReadFromJsonAsync<GreenhouseResponse>();

        if (data is null)
        {
            return NotFound();
        }

        // Load saved URLs so the same job is not imported twice
        List<string?> existingUrls = await _db.Jobs.Select(j => j.Url).ToListAsync();
        int added = 0;

        foreach (GreenhouseJob item in data.Jobs)
        {
            if (existingUrls.Contains(item.Url))
            {
                continue;
            }

            _db.Jobs.Add(new Job { Title = item.Title, Company = company, Url = item.Url });
            added++;
        }

        // Save all new jobs in one call
        await _db.SaveChangesAsync();

        return Ok(new { added });
    }
}