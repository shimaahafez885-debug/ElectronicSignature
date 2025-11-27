namespace ElectronicSignature.ViewModel
{
    public class GlobalAdminDashboardViewModel
    {
        public int TotalDocuments { get; set; }
        public int SignedDocuments { get; set; }
        public int UnsignedDocuments { get; set; }
        public List<DocumentViewModel> RecentlyUploadedDocuments { get; set; }
        public List<DocumentViewModel> RecentlySignedDocuments { get; set; }
    }
}
