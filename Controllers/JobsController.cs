using JobFit.Data;
using JobFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace JobFit.Controllers;

[ApiController]
[Route("jobs")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;

    // C# PRAKSA: ne stvaraš bazu sam, ASP.NET ti je preda (dependency injection)
    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /jobs
    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetAll()
    {
        List<Job> jobs = await _db.Jobs.ToListAsync(); // SELECT * FROM Jobs
        return Ok(jobs);
    }

    // GET /jobs/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Job>> GetById(int id)
    {
        Job? job = await _db.Jobs.FindAsync(id); // traži po primarnom ključu

        if (job is null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    // POST /jobs
    [HttpPost]
    public async Task<ActionResult<Job>> Create(CreateJobRequest request)
    {
        Job job = new Job
        {
            Title = request.Title,
            Company = request.Company,
            Url = request.Url
        };

        _db.Jobs.Add(job);           // samo pripremi, još nije u bazi
        await _db.SaveChangesAsync(); // INSERT, baza sama dodijeli Id

        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }
}