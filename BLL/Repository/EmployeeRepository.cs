using BLL.Interfaces;
using DAL.Context;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Repository
{
    public class EmployeeRepository : GenaricRepository<Employee>, IEmployeeRepository
    {

        public EmployeeRepository(ITIMVCContext iTIMVCContext) : base(iTIMVCContext)
        {}


        public IEnumerable<Employee> GetEmployeesByName(string name)
        => _iTIMVCContext.Employees.Where(e => e.Name.ToLower().Contains(name.ToLower()));

    }
}
