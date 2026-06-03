using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Column(TypeName = "varchar")]
        [MaxLength(20, ErrorMessage = "Max Length of Name is 20 ")]
        public string Name { get; set; }
        public string Salary { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string? Image { get; set; }
        public DateOnly DeployDate { get; set; }
        public DateTime CreationDate { get; set; }
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

    }
}
