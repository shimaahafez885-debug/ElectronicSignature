using ElectronicSignature.Models;
using System.ComponentModel.DataAnnotations;
namespace ElectronicSignature.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public int? DepartmentAdminId { get; set; }
        public user DepartmentAdmin { get; set; }

        public ICollection<user> Users { get; set; }
    }
}