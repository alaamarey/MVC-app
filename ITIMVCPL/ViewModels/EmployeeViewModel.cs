using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class EmployeeViewModel
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [MinLength(3, ErrorMessage = "Min Length of Name is 3 ")]
        [MaxLength(20, ErrorMessage = "Max Length of Name is 20 ")]
        [UniqueName]
        public string Name { get; set; }


        [Range(20, 50)]
        public int Age { get; set; }
        [Range(10000, 30000)]
        public string Salary { get; set; }
        public DateTime CreationDate { get; set; }
        [Required(ErrorMessage = "Address is Required")]
        public string Address { get; set; }

        [DisplayName("Image")]
        public IFormFile? File { get; set; }

        public string? Image { get; set; }

        [DisplayName("Department")]
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

    }
}
