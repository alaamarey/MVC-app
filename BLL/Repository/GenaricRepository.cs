using BLL.Interfaces;
using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace BLL.Repository
{
    public class GenaricRepository<T> : IGenaricRepository<T> where T : class
    {
        internal protected ITIMVCContext _iTIMVCContext;

        public GenaricRepository(ITIMVCContext iTIMVCContext)
        {
            _iTIMVCContext = iTIMVCContext;
        }

        public IEnumerable<T> Index()
        => _iTIMVCContext.Set<T>();


        public void Add(T record)
             => _iTIMVCContext.Set<T>().Add(record);

        public void Delete(T record)
            => _iTIMVCContext.Set<T>().Remove(record);

        public void Edit(T record)
         => _iTIMVCContext.Set<T>().Update(record);

        public T? Get(int? id)
        {
            //if (typeof(T) == typeof(Employee))
            //return  _iTIMVCContext.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id) as T;
            //else
            return _iTIMVCContext.Set<T>().Find(id);
        }

    }
}
