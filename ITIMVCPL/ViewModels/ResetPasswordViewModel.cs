using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class ResetPasswordViewModel
    {

        [Required(ErrorMessage = "Password is Required ")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Password is Required ")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "No Match Password")]
        public string ConfirmPassword { get; set; }

    }
}
