using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IGenaricRepository<T>
    {
        public IEnumerable<T> Index();
        public T? Get(int? id);
        public void Add(T record);
        public void Edit(T record);
        public void Delete(T record);
    }
}
