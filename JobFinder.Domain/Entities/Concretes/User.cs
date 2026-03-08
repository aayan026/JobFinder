using JobFinder.Domain.Entities.Abstract;
using JobFinder.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobFinder.Domain.Entities.Concretes;

public class User:IdentityUser,IBaseEntity
{
    public UserType UserType { get; set; }

    public bool IsApprovedCompany { get; set; }
}
