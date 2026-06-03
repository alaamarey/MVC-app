using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class UserViewModel
    {

        public string Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [MinLength(3, ErrorMessage = "Min Length of Name is 3 ")]
        [MaxLength(20, ErrorMessage = "Max Length of Name is 20 ")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Address is Required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }


        [Required(ErrorMessage = "Phone is Required")]
        [Phone]
        public string PhoneNumber { get; set; }

        [Range(1, 2, ErrorMessage = "Must Choose Gender")]
        public Gender Gender { get; set; }
        public string Password { get; set; }
        public IList<string>? Roles  { get; set; }
    }
}
