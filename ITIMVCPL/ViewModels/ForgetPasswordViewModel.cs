using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = " Email  is Required")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
