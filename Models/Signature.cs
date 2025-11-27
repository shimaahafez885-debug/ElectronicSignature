using ElectronicSignature.Models;
using System.ComponentModel.DataAnnotations;
namespace ElectronicSignature.Models
{
    public class Signature
    {
        [Key]
        public int SignatureId { get; set; }

        public int? DocumentId { get; set; }
        public Document Document { get; set; }

        public int UserId { get; set; }
        public user Signer { get; set; }

        [Required]
        public string SignatureImage { get; set; }

        public string UserSignatureFilePath { get; set; }

        [Required]
        public DateTime SignedDate { get; set; }
    }
}