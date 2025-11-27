using ElectronicSignature.Models;
using ElectronicSignature.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;


namespace ElectronicSignature.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDBContext _context;

        public UsersController(AppDBContext context)
        {
            _context = context;
        }

            // GET: Users
            public async Task<IActionResult> Index()
            {
                // Fetch users including their roles and departments
                var users = await _context.Users
                                          .Include(u => u.Role)
                                          .Include(u => u.Department)
                                          .ToListAsync();

                // Convert to UserViewModel for display
                var userVMList = users.Select(u => new UserViewModel
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email,
                    RoleId = u.RoleId,
                    DepartmentId = u.DepartmentId,
                    AvailableRoles = GetRoles(),
                    AvailableDepartments = GetDepartments()
                }).ToList();

                return View(userVMList);
            }



        public async Task<IActionResult> Details(int id)
        {
            var user = await _context.Users
                                     .Include(u => u.Role)
                                     .Include(u => u.Department)
                                     .FirstOrDefaultAsync(m => m.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            var userVM = new UserViewModel
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                DepartmentId = user.DepartmentId,
                AvailableRoles = GetRoles(),
                AvailableDepartments = GetDepartments()
            };

            return View(userVM);
        }


        // GET: Users/Create
        public IActionResult Create()
        {
            var userVM = new UserViewModel
            {
                AvailableRoles = GetRoles(),
                AvailableDepartments = GetDepartments()
            };

            return View(userVM);
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel userVM)
        {
            if (!ModelState.IsValid)
            {
                // Hash the password before saving
                string hashedPassword = HashPassword(userVM.UserName, userVM.PasswordHash);

                var newUser = new user
                {
                    UserName = userVM.UserName,
                    PasswordHash = hashedPassword,
                    Email = userVM.Email,
                    RoleId = userVM.RoleId,
                    DepartmentId = userVM.DepartmentId
                };
                Console.WriteLine(userVM.UserId);
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            userVM.AvailableRoles = GetRoles();
            userVM.AvailableDepartments = GetDepartments();
            
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userVM = new UserViewModel
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                DepartmentId = user.DepartmentId,
                AvailableRoles = GetRoles(),
                AvailableDepartments = GetDepartments()
            };

            return View(userVM);
        }


        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserViewModel userVM)
        {
            // Check if the ID from the form matches the ID in the route
            if (id != userVM.UserId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing user entity
                    var user = await _context.Users.FindAsync(id);
                    if (user == null)
                    {
                        return NotFound();
                    }

                    // Update the user entity's properties with values from the view model
                    user.UserName = userVM.UserName;
                    user.Email = userVM.Email;
                    user.RoleId = userVM.RoleId;
                    user.DepartmentId = userVM.DepartmentId;

                    //// Only update the password if a new one is provided
                    //if (!string.IsNullOrEmpty(userVM.PasswordHash))
                    //{
                    //    user.PasswordHash = HashPassword(userVM.UserName, userVM.PasswordHash);
                    //}

                    // Mark the entity as modified
                    _context.Entry(user).State = EntityState.Modified;

                    // Save changes to the database
                    await _context.SaveChangesAsync();

                    // Redirect to the index page after a successful update
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(userVM.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // If the model state is invalid, re-populate the dropdown lists
            userVM.AvailableRoles = GetRoles();
            userVM.AvailableDepartments = GetDepartments();
            return RedirectToAction(nameof(Index));
        }





        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Department)
                .FirstOrDefaultAsync(m => m.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            var userVM = new UserViewModel
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                DepartmentId = user.DepartmentId,
                AvailableRoles = GetRoles(),
                AvailableDepartments = GetDepartments()

            };
            return View(userVM);
            //if (userVM != null)
            //{
            //    _context.Users.Remove(user);
            //    await _context.SaveChangesAsync();
            //}
            //return RedirectToAction(nameof(Index));
        }

       // POST: Users / DeleteConfirmed / 5
       [HttpPost, ActionName("DeleteConfirmed")]
       [ValidateAntiForgeryToken]

            public async Task<IActionResult> DeleteConfirmed(int UserId)
            {
                var user = await _context.Users.FindAsync(UserId);
                if (user != null)
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
        
            private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }


        
        private List<SelectListItem> GetRoles()
        {
            return _context.Roles
                .Select(r => new SelectListItem
                {
                    Value = r.RoleId.ToString(),
                    Text = r.Name
                })
                .ToList();
        }

        private List<SelectListItem> GetDepartments()
        {
            return _context.Departments
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.Name
                })
                .ToList();
        }

        private string HashPassword(string userName, string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(userName + password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
