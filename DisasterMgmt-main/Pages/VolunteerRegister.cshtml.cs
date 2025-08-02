using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DisasterMgmtSystem.Data;
using DisasterMgmtSystem.Models;

namespace DisasterMgmtSystem.Pages
{
    public class VolunteerRegisterModel : PageModel
    {
        private readonly MongoDBContext _context;

        public VolunteerRegisterModel(MongoDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public VolunteerInput Input { get; set; }

        public class VolunteerInput
        {
            public string Username { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Location { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var volunteer = new Volunteer
            {
                Username = Input.Username,
                Email = Input.Email,
                PhoneNumber = Input.PhoneNumber,
                Location = Input.Location,
                RegisteredOn = DateTime.UtcNow
            };

            await _context.Volunteers.InsertOneAsync(volunteer);

            return RedirectToPage("/ViewDisasters");
        }
    }
}
