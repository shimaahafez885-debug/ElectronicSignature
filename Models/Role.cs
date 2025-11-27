using System.ComponentModel.DataAnnotations;

namespace ElectronicSignature.Models
{
    public class Role
    {
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public ICollection<user> Users { get; set; }
    }
}
