using JobFit.Controllers;
using JobFit.Data;
using JobFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobFit.Tests;

public class JobsControllerTests
{
    // Every test gets its own empty in-memory database
    private static AppDbContext CreateDatabase()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_WithSearch_ReturnsOnlyMatchingJobs()
    {
        // Arrange
        AppDbContext db = CreateDatabase();
        db.Jobs.Add(new Job { Title = "Junior Developer", Company = "A" });
        db.Jobs.Add(new Job { Title = "Designer", Company = "B" });
        await db.SaveChangesAsync();
        JobsController controller = new JobsController(db, new HttpClient());

        // Act
        ActionResult<List<Job>> result = await controller.GetAll("Junior", null);

        // Assert
        OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
        List<Job> jobs = Assert.IsType<List<Job>>(ok.Value);
        Job job = Assert.Single(jobs);
        Assert.Equal("Junior Developer", job.Title);
    }

    [Fact]
    public async Task UpdateStatus_ExistingJob_SavesNewStatus()
    {
        // Arrange
        AppDbContext db = CreateDatabase();
        Job job = new Job { Title = "Junior Developer", Company = "A" };
        db.Jobs.Add(job);
        await db.SaveChangesAsync();
        JobsController controller = new JobsController(db, new HttpClient());

        // Act
        await controller.UpdateStatus(job.Id, new UpdateStatusRequest { Status = JobStatus.Applied });

        // Assert
        Job? savedJob = await db.Jobs.FindAsync(job.Id);
        Assert.NotNull(savedJob);
        Assert.Equal(JobStatus.Applied, savedJob!.Status);
    }

    [Fact]
    public async Task Delete_ExistingJob_RemovesJob()
    {
        // Arrange
        AppDbContext db = CreateDatabase();
        Job job = new Job { Title = "Junior Developer", Company = "A" };
        db.Jobs.Add(job);
        await db.SaveChangesAsync();
        JobsController controller = new JobsController(db, new HttpClient());

        // Act
        ActionResult result = await controller.Delete(job.Id);

        // Assert
        Assert.IsType<NoContentResult>(result);
        Assert.Null(await db.Jobs.FindAsync(job.Id));
    }

    [Fact]
    public async Task GetById_MissingJob_ReturnsNotFound()
    {
        // Arrange
        AppDbContext db = CreateDatabase();
        JobsController controller = new JobsController(db, new HttpClient());

        // Act
        ActionResult<Job> result = await controller.GetById(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }
}