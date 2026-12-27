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


    // GET /jobs?search=junior&status=Applied - returns jobs, both filters are optional
    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetAll(string? search, JobStatus? status)
    {
        IQueryable<Job> query = _db.Jobs;

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(j => j.Title.Contains(search));
        }

        if (status is not null)
        {
            query = query.Where(j => j.Status == status);
        }

        // The database is queried only here, with all filters applied
        List<Job> jobs = await query.ToListAsync();
        return Ok(jobs);
    }


    // GET /jobs/stats - returns the number of jobs for each status
    [HttpGet("stats")]
    public async Task<ActionResult<List<StatusCount>>> GetStats()
    {
        List<StatusCount> stats = await _db.Jobs
            .GroupBy(j => j.Status)
            .OrderBy(g => g.Key)
            .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(stats);
    }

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
    
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<Job>> UpdateStatus(int id, UpdateStatusRequest request)
    {
        Job? job = await _db.Jobs.FindAsync(id);

        if (job is null)
        {
            return NotFound();
        }

        
        job.Status = request.Status!.Value;
        await _db.SaveChangesAsync();

        return Ok(job);
    }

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