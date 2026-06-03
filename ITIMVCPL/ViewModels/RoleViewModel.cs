using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class RoleViewModel
    {


        public string Id { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        [MinLength(3, ErrorMessage = "Min Length of Name is 3 ")]
        [MaxLength(20, ErrorMessage = "Max Length of Name is 20 ")]
        public string Name { get; set; }


        public IList<string>? Users { get; set; }

        public RoleViewModel()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
