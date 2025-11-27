using ElectronicSignature.Models;
using ElectronicSignature.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ElectronicSignature.Controllers
{
    public class UserSignaturesController : Controller
    {
        private readonly AppDBContext _context;

        public UserSignaturesController(AppDBContext context)
        {
            _context = context;
        }

        // GET: UserSignatures
        public async Task<IActionResult> Index()
        {
            var signatures = await _context.Signatures
                                            .Include(s => s.Signer)
                                            .Include(s => s.Document)
                                            .ToListAsync();
            return View(signatures);
        }

        // GET: UserSignatures/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var signature = await _context.Signatures
                                          .Include(s => s.Signer)
                                          .Include(s => s.Document)
                                          .FirstOrDefaultAsync(m => m.SignatureId == id);
            if (signature == null) return NotFound();

            return View(signature);
        }

        // GET: UserSignatures/Create
        public async Task<IActionResult> Create()
        {
            var users = await _context.Users
                                      .Select(u => new SelectListItem
                                      {
                                          Value = u.UserId.ToString(),
                                          Text = u.UserName
                                      })
                                      .ToListAsync();

            var viewModel = new UserSignatureViewModel
            {
                SignedDate = DateTime.Now,
                Users = users
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserSignatureViewModel viewModel, IFormFile signatureImage)
        {
            if (!ModelState.IsValid)
            {
                // Check if the user already has a signature
                var existingSignature = await _context.Signatures
                                                      .FirstOrDefaultAsync(s => s.UserId == viewModel.UserId);
                if (existingSignature != null)
                {
                    ModelState.AddModelError("", "This user already has a signature.");
                    viewModel.Users = await _context.Users
                                                    .Select(u => new SelectListItem
                                                    {
                                                        Value = u.UserId.ToString(),
                                                        Text = u.UserName
                                                    })
                                                    .ToListAsync();
                    return View(viewModel);
                }

                string uniqueFileName = null;

                if (signatureImage != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(signatureImage.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await signatureImage.CopyToAsync(fileStream);
                    }
                }

                var signature = new Signature
                {
                    UserId = viewModel.UserId,
                    SignatureImage = uniqueFileName,
                    UserSignatureFilePath = $"~/uploads/{uniqueFileName}", // Set the UserSignatureFilePath property to the path of the saved file
                    SignedDate = viewModel.SignedDate
                };

                _context.Add(signature);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If the model state is invalid, re-populate the dropdown lists
            viewModel.Users = await _context.Users
                                            .Select(u => new SelectListItem
                                            {
                                                Value = u.UserId.ToString(),
                                                Text = u.UserName
                                            })
                                            .ToListAsync();

            return View(viewModel);
        }


        // GET: UserSignatures/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var signature = await _context.Signatures
                                          .Include(s => s.Signer)
                                          .FirstOrDefaultAsync(s => s.SignatureId == id);
            if (signature == null)
            {
                return NotFound();
            }

            // Populate the Users dropdown list
            var users = await _context.Users
                                      .Select(u => new SelectListItem
                                      {
                                          Value = u.UserId.ToString(),
                                          Text = u.UserName
                                      })
                                      .ToListAsync();

            var viewModel = new UserSignatureViewModel
            {
                SignatureId = signature.SignatureId,
                UserId = signature.UserId,
                UserName = signature.Signer.UserName,
                SignatureImage = signature.SignatureImage, // Assuming you store the path
                SignedDate = signature.SignedDate,
                Users = users // Assign the populated users list to the view model
            };

            return View(viewModel);
        }

        // POST: UserSignatures/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserSignatureViewModel viewModel, IFormFile newSignatureImage)
        {
            if (id != viewModel.SignatureId)
            {
                return NotFound();
            }

            var signature = await _context.Signatures.Include(s => s.Signer)
                .SingleOrDefaultAsync(s => s.SignatureId == id);

            if (signature == null)
                return NotFound();

            var oldSignatureImage = signature.SignatureImage;

            signature.UserId = viewModel.UserId;
            signature.SignedDate = viewModel.SignedDate;

            if (newSignatureImage != null)
            {
                signature.SignatureImage = await SaveSignatureImage(newSignatureImage);
                signature.SignedDate = DateTime.Now; // Update the date when a new image is uploaded
            }
            else
            {
                signature.SignatureImage = viewModel.SignatureImage; // Keep the existing image if no new image is uploaded
            }

            var affectedRows = await _context.SaveChangesAsync();

            if (affectedRows > 0 && newSignatureImage != null && !string.IsNullOrEmpty(oldSignatureImage))
            {
                var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", oldSignatureImage);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveSignatureImage(IFormFile signatureImage)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(signatureImage.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await signatureImage.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }

        // GET: UserSignatures/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var signature = await _context.Signatures
                                          .Include(s => s.Signer)
                                          .Include(s => s.Document)
                                          .FirstOrDefaultAsync(m => m.SignatureId == id);
            if (signature == null) return NotFound();

            return View(signature);
        }

        // POST: UserSignatures/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var signature = await _context.Signatures.FindAsync(id);
            if (signature != null)
            {
                _context.Signatures.Remove(signature);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool SignatureExists(int id)
        {
            return _context.Signatures.Any(e => e.SignatureId == id);
        }
    }
}
