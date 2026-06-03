using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ITIMVCPL.ViewModels
{
    public class UserRolesViewModel
    {
        [DisplayName ("User Names")]
        public List<string>? UserNames { get; set; }
        
        [DisplayName("Role Names")]
        public List<string>? RoleNames { get; set; }
    }
}
