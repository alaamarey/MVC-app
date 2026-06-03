using DAL.Context;
using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class UniqueNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? name = null;
            if (value is not null)
            {
                var context = (ITIMVCContext)validationContext.GetService(typeof(ITIMVCContext))!;
                name = value?.ToString();

                var currentEmployee = (EmployeeViewModel)validationContext.ObjectInstance;
                var exists = context.Employees.Any(e => e.Id != currentEmployee.Id && e.Name == currentEmployee.Name);
                //var employee = context.Employees.FirstOrDefault(e => e.Name.ToLower() == name.ToLower());
                if (exists)
                    return new ValidationResult("Name must be Unique");
            }
            return ValidationResult.Success;
        }
    }
}
