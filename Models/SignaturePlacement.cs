using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicSignature.Models
{
    public class SignaturePlacement
    {
        [Key]
        public int SignaturePlacementId { get; set; }

        public int X { get; set; }  // Start of the range
        public int Y { get; set; }    // End of the range
        public float Width { get; set; }
        public float Height { get; set; }
        public int PageNumber { get; set; }

        public int SignatureId { get; set; }
        [ForeignKey("SignatureId")]
        public Signature Signature { get; set; }
    }
}

