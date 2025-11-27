using ElectronicSignature.Models;
using ElectronicSignature.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Document = ElectronicSignature.Models.Document;
using Microsoft.Office.Interop.Word;
using Microsoft.Office.Core;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml.Packaging;
using System.Text;


namespace ElectronicSignature.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly AppDBContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<DocumentsController> _logger;

        public DocumentsController(AppDBContext context, IWebHostEnvironment webHostEnvironment, ILogger<DocumentsController> logger)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Documents
        public async Task<IActionResult> Index()
        {
            var documents = await _context.Documents
                                          .Include(d => d.Uploader)
                                          .Include(d => d.AssignedTo)
                                          .ToListAsync();
            return View(documents);
        }

        // GET: Documents/Create
        public async Task<IActionResult> Create()
        {
            var users = await _context.Users
                                       .Select(u => new SelectListItem
                                       {
                                           Value = u.UserId.ToString(),
                                           Text = u.UserName
                                       })
                                       .ToListAsync();

            var viewModel = new DocumentViewModel
            {
                Users = users
            };

            return View(viewModel);
        }

        // POST: Documents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DocumentViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                string uniqueFileName = null;

                if (viewModel.DocumentFile != null)
                {
                    string uploadsFolder = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + System.IO.Path.GetFileName(viewModel.DocumentFile.FileName);

                    string filePath = System.IO.Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.DocumentFile.CopyToAsync(fileStream);
                    }

                    var uploader = await _context.Users.FindAsync(viewModel.Uploader);

                    var document = new Document
                    {
                        Title = viewModel.Title, // Ensure Title is set from viewModel
                        FilePath = filePath,
                        UploadDate = DateTime.Now,
                        Uploader = uploader, // Assign the fetched user entity
                        AssignedToId = viewModel.AssignedToUserId,
                        IsSigned = false,
                        SignatureFilePath = string.Empty // Ensure SignatureFilePath is set
                    };

                    _context.Documents.Add(document);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            viewModel.Users = await _context.Users
                                             .Select(u => new SelectListItem
                                             {
                                                 Value = u.UserId.ToString(),
                                                 Text = u.UserName
                                             })
                                             .ToListAsync();

            return View(viewModel); // Ensure the view is returned instead of redirecting
        }






        // GET: Documents/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var document = _context.Documents
                                   .Include(d => d.Uploader)
                                   .FirstOrDefault(d => d.DocumentId == id);

            if (document == null)
            {
                return NotFound();
            }

            var model = new DocumentDetailsViewModel
            {
                DocumentId = document.DocumentId,
                Title = document.Title,
                FilePath = document.FilePath,
                UploadDate = document.UploadDate,
                UploaderName = document.Uploader?.UserName, // Use null-conditional operator
                AssignedToName = document.AssignedTo?.UserName, // Use null-conditional operator
                IsSigned = document.IsSigned,
                SignatureFilePath = document.SignatureFilePath
            };

            return View(model);
        }


        // POST: Documents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DocumentDetailsViewModel model)
        {
            if (id != model.DocumentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var document = _context.Documents
                                       .Include(d => d.Uploader)
                                       .FirstOrDefault(d => d.DocumentId == id);

                if (document == null)
                {
                    return NotFound();
                }

                document.Title = model.Title;
                document.IsSigned = model.IsSigned;
                document.SignatureFilePath = model.SignatureFilePath;

                try
                {
                    _context.Update(document);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Documents.Any(e => e.DocumentId == document.DocumentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }


    }
} 