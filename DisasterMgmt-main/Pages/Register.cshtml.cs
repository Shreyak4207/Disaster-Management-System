using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DisasterMgmtSystem.Data;
using DisasterMgmtSystem.Models;
using MongoDB.Driver;

public class RegisterModel : PageModel
{
    private readonly MongoDBContext _context;

    public RegisterModel(MongoDBContext context)
    {
        _context = context;
    }

    [BindProperty]
    public RegisterInput Input { get; set; }

    public class RegisterInput
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Location { get; set; }
        public string PhoneNumber { get; set; }  // ✅ NEW
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new User
        {
            Username = Input.Username,
            Email = Input.Email,
            Password = Input.Password, // Consider hashing in production
            Location = Input.Location,
            PhoneNumber = Input.PhoneNumber // ✅ NEW
        };

        await _context.Users.InsertOneAsync(user);

        return RedirectToPage("/Login");
    }
}
