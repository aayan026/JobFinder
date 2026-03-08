using JobFinder.Domain.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobFinder.Domain.Entities.Concretes;

public class JobApplication : BaseEntity
{
    public int JobId { get; set; }

    public int UserId { get; set; }

    public DateTime ApplyDate { get; set; }

    public Job Job { get; set; }

    public User User { get; set; }

}
