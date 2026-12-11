using JobBoard.Domain.Models;
using JobBoard.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Common.Interfaces;

public interface IJobBoardDbContext
{
    DbSet<Employer> Employers { get; }
    DbSet<Candidate> Candidates { get; }
    DbSet<Job> Jobs { get; }
    DbSet<JobApplication> JobApplications { get; }
    DbSet<Resume> Resumes { get; }
    DbSet<Notification> Notifications { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
