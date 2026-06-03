using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class DepartmentViewModel
    {

        public int? Id { get; set; }
        [Range(1, 20, ErrorMessage = "Code Of Department must From 1 to 20")]
        public int Code { get; set; }
        [StringLength(30, ErrorMessage = "Max Length Of Department is 30 ")]
        [Required(ErrorMessage = "Name is Required")]
        [Remote("UniqueName", "Department", ErrorMessage = "Name must be Unique" , AdditionalFields = "Id")]
        public string Name { get; set; }
        [StringLength(50, ErrorMessage = "Max Length Of Department is 50 ")]
        public string Description { get; set; }

        [DisplayName("Employees Name")]
        public List<string> EmployeesName { get; set; } = new List<string>();
    }
}
