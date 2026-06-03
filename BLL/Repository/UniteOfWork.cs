using BLL.Interfaces;
using DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Repository
{
    public class UniteOfWork : IUniteOfWork
    {
        private readonly ITIMVCContext _iTIMVCContext;

        public IEmployeeRepository EmployeeRepository { get; set; }
        public IDepartmentRepository DepartmentRepository { get; set; }


        public UniteOfWork(ITIMVCContext iTIMVCContext)
        {
            EmployeeRepository = new EmployeeRepository(iTIMVCContext);
            DepartmentRepository = new DepartmentRepository(iTIMVCContext);
            _iTIMVCContext = iTIMVCContext;
        }

        public int Complete()
       => _iTIMVCContext.SaveChanges();

        public void Dispose()
         => _iTIMVCContext.Dispose();
    }
}
