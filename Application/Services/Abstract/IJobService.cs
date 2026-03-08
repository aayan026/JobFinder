using JobFinder.Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Abstract;

public interface IJobService
{
    Task<List<Job>> GetAllJobs();

    Task<Job> GetJobById(int id);

    Task CreateJob(Job job);

    Task ApproveJob(int id);
}
