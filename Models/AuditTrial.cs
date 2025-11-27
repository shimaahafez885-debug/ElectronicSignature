using System.ComponentModel.DataAnnotations;

namespace ElectronicSignature.Models
{
    public class AuditTrial
    {
        [Key]
        public int AuditTrialId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; }
        public int UserID { get; set; }
        public user user { get; set; }

        public int DocumentId { get; set; }
        public Document Document { get; set; }

        [Required]
        public DateTime ActionDate { get; set; }



    }
}
