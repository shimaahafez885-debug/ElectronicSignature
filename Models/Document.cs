using System.Collections.Generic;

namespace ElectronicSignature.Models
{
    public class Document
    {
        public int DocumentId { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadDate { get; set; }
        public user Uploader { get; set; }
        public int UploaderId { get; set; }
        public int? AssignedToId { get; set; }
        public user AssignedTo { get; set; }
        public bool IsSigned { get; set; }
        public string? SignatureFilePath { get; set; }

        public ICollection<Signature> Signatures { get; set; }
        public ICollection<AuditTrial> AuditTrials { get; set; }
    }
}








