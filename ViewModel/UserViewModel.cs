using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ElectronicSignature.ViewModel
{
    public class UserViewModel
    {
       
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; }
        [Required]
        public int RoleId { get; set; } // GlobalAdmin, DepartmentAdmin, or User

        [Required]
        public int DepartmentId { get; set; }

        // Properties for dropdown lists
        public IEnumerable<SelectListItem> AvailableRoles { get; set; }
        public IEnumerable<SelectListItem> AvailableDepartments { get; set; }
    }
}
