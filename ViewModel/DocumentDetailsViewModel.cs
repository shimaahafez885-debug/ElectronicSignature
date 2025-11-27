namespace ElectronicSignature.ViewModel
{
    public class DocumentDetailsViewModel
    {
        public int DocumentId { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadDate { get; set; }
        public string UploaderName { get; set; }
        public string AssignedToName { get; set; }
        public bool IsSigned { get; set; }
        public string SignatureFilePath { get; set; }

      
    }
}
