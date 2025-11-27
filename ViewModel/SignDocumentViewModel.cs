using System.ComponentModel.DataAnnotations;
using ElectronicSignature.Models;
using Microsoft.AspNetCore.Http;

namespace ElectronicSignature.ViewModel
{
    public class SignDocumentViewModel
    {
        public int DocumentId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        public int UserId { get; set; }
        public IFormFile SignatureImage { get; set; }
        public string PdfFilePath { get; set; }
        public int? AssignedToId { get; set; }
        public bool IsSigned { get; set; }
        public string UserSignatureFilePath { get; set; }
        public List<SignaturePlacement> SignaturePlacements { get; set; }
        public string SignaturePlacementsJson { get; set; }
    }
}

