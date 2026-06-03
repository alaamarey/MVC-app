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
    public class DepartmentRepository : GenaricRepository<Department> ,  IDepartmentRepository
    {
        public DepartmentRepository(ITIMVCContext iTIMVCContext):base(iTIMVCContext){}
    }
}
