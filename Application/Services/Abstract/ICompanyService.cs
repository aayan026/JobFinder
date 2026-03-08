using JobFinder.Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Abstract
{
    public interface ICompanyService
    {
        Task<List<Company>> GetAllCompanies();

        Task<Company> GetCompanyById(int id);

        Task CreateCompany(Company Company);

    }
}
