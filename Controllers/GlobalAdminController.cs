using ElectronicSignature.Models;
using ElectronicSignature.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ElectronicSignature.Controllers
{
    public class GlobalAdminController : Controller
    {
        private readonly AppDBContext _context;

        public GlobalAdminController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var viewModel = new GlobalAdminDashboardViewModel
                {
                    TotalDocuments = await _context.Documents.CountAsync(),
                    SignedDocuments = await _context.Documents.CountAsync(d => d.Signatures.Any()),
                    UnsignedDocuments = await _context.Documents.CountAsync(d => !d.Signatures.Any()),
                    RecentlyUploadedDocuments = await _context.Documents
                        .OrderByDescending(d => d.UploadDate)
                        .Take(10)
                        .Select(d => new DocumentViewModel
                        {
                            DocumentId = d.DocumentId,
                            Title = d.Title,
                            UploadDate = d.UploadDate,
                            Uploader = d.Uploader != null ? d.Uploader.UserId : 0, // Handle nullable Uploader
                            UploaderName = d.Uploader != null ? d.Uploader.UserName : "Unknown" // Handle nullable Uploader
                            
                        })
                        .ToListAsync(),
                    RecentlySignedDocuments = await _context.Signatures
                        .OrderByDescending(s => s.SignedDate)
                        .Take(10)
                        .Select(s => new DocumentViewModel
                        {
                            DocumentId = s.Document != null ? s.Document.DocumentId : 0, // Handle nullable Document
                            Title = s.Document != null ? s.Document.Title : "Unknown", // Handle nullable Document
                            UploadDate = s.Document != null ? s.Document.UploadDate : DateTime.MinValue, // Handle nullable Document
                            Uploader = s.Document != null && s.Document.Uploader != null ? s.Document.Uploader.UserId : 0, // Handle nested nullable Uploader
                            UploaderName = s.Document != null && s.Document.Uploader != null ? s.Document.Uploader.UserName : "Unknown" // Handle nested nullable Uploader
                        })
                        .ToListAsync()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Handle or log the exception as needed
                Console.WriteLine($"Exception occurred in Dashboard action: {ex.Message}");
                throw; // Optionally rethrow or handle the exception
            }
        }


    }
}
