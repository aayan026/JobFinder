using JobFinder.Domain.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobFinder.Domain.Entities.Concretes;

public class Company:BaseEntity
{
    public string Name { get; set; }
    public int UserId { get; set; }
    public List<Job> Jobs { get; set; }
}
