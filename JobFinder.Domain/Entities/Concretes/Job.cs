using JobFinder.Domain.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobFinder.Domain.Entities.Concretes;

public class Job : BaseEntity
{
    public string Title { get; set; }

    public string Description { get; set; }

    public int CompanyId { get; set; }

    public bool IsApproved { get; set; }

    public DateTime CreatedDate { get; set; }

    public Company Company { get; set; }

    public List<JobApplication> Applications { get; set; }

}
