using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DisasterMgmtSystem.Models;
using DisasterMgmtSystem.Services;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using MongoDB.Driver;
using System;
using Microsoft.Extensions.Configuration;
using DisasterMgmtSystem.Data;
using System.Net.Http;

namespace DisasterMgmtSystem.Pages
{
    public class ReportDisasterModel : PageModel
    {
        private readonly MongoDBContext _dbContext;
        private readonly EmailService _emailService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public ReportDisasterModel(MongoDBContext dbContext, EmailService emailService, IConfiguration config, IWebHostEnvironment env)
        {
            _dbContext = dbContext;
            _emailService = emailService;
            _config = config;
            _env = env;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        public string Message { get; set; }

        public class InputModel
        {
            [Required]
            public string Title { get; set; }

            [Required]
            public string Description { get; set; }

            [Required]
            public string Location { get; set; } // latitude,longitude string
        }

        public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
        return Page();

    string imagePath = null;

    if (ImageFile != null)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageFile.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await ImageFile.CopyToAsync(stream);
        }

        imagePath = "/uploads/" + uniqueFileName;
    }

    // 🟡 Convert coordinates to proper location name using OpenCage
    string locationName = await GetLocationNameAsync(Input.Location);

    var disaster = new Disaster
    {
        Title = Input.Title,
        Description = Input.Description,
        Location = locationName, // 🟢 Save proper location name here
        ImagePath = imagePath,
        ReportedAt = DateTime.UtcNow
    };

    await _dbContext.Disasters.InsertOneAsync(disaster);

    // Send email
    string emailBody = $"New Disaster Reported:\n\nTitle: {disaster.Title}\nDescription: {disaster.Description}\nLocation: {disaster.Location}";
    await _emailService.SendEmailAsync(_config["EmailSettings:SenderEmail"], "New Disaster Alert", emailBody);

    Message = "Disaster reported and email sent!";
    ModelState.Clear();
    return Page();
}

        // ✅ Call OpenCage API to get formatted address from coordinates
        public async Task<string> GetLocationNameAsync(string coordinates)
        {
            var apiKey = "02d398207d3943369dd0f0a58f93aa8f";
            var url = $"https://api.opencagedata.com/geocode/v1/json?q={coordinates}&key={apiKey}";

            using var client = new HttpClient();
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(content);

                if (data.results.Count > 0)
                {
                    return data.results[0].formatted;
                }
            }

            return "Unknown Location";
        }
    }
}
