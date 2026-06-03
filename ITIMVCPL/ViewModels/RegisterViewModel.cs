using DAL.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class RegisterViewModel
    {

        [Required(ErrorMessage = "Name is Required")]
        [MinLength(3, ErrorMessage = "Min Length of UserName is 3")]
        [MaxLength(20, ErrorMessage = "Max Length of UserName is 20")]
        public string UserName { get; set; }
        [Required(ErrorMessage = " Email  is Required")]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9\s,.\-/#]{5,200}$", ErrorMessage = "Please enter a valid address")]
        public string? Address { get; set; }
        [Range(1, 2, ErrorMessage = "Must Choose Gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Password is Required ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "Password is Required ")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "No Match Password")]
        public string ConfirmPassword { get; set; }


    }
}
