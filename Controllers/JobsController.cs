using JobFit.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobFit.Controllers;

[ApiController]
[Route("jobs")]
public class JobsController : ControllerBase
{
    // static: ista lista za sve zahtjeve, briše se gašenjem aplikacije
    private static readonly List<Job> Jobs =
    [
        new Job { Id = 1, Title = "Junior .NET Developer", Company = "Test d.o.o." }
    ];
    private static int nextId = 2;

    // GET /jobs
    [HttpGet]
    public ActionResult<List<Job>> GetAll()
    {
        return Ok(Jobs);
    }

    // GET /jobs/{id}
    [HttpGet("{id}")]
    public ActionResult<Job> GetById(int id)  // "5" sam pretvara u broj
    {
        Job? job = Jobs.FirstOrDefault(j => j.Id == id);

        if (job is null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    // POST /jobs: dodaj novi oglas
    [HttpPost]
    public ActionResult<Job> Create(CreateJobRequest request) // request = req.body
    {
        // Provjera nije potrebna: zbog [ApiController] neispravan unos sam dobije 400

        Job job = new Job
        {
            Id = nextId,
            Title = request.Title,
            Company = request.Company,
            Url = request.Url
        };

        nextId++;
        Jobs.Add(job); // kao push()

        // Status 201 i adresa novog oglasa, npr. /jobs/2
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }
}