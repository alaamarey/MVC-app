using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Department
    {
        public int Id { get; set; }
        public int Code { get; set; }
        [Column(TypeName = "VARCHAR")]
        [MaxLength(30)]
        public string Name { get; set; }
        [Column(TypeName = "VARCHAR")]
        [MaxLength(30)]

        public string Description { get; set; }

        public virtual ICollection<Employee>? Employees { get; set; } = new HashSet<Employee>();

    }
}
