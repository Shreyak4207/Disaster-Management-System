using Microsoft.AspNetCore.Mvc.RazorPages;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using DisasterMgmtSystem.Models;
using System;

public class ViewDisastersModel : PageModel
{
    public List<Disaster> Reports { get; set; } = new();

    public void OnGet()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var db = client.GetDatabase("DisasterMgmt"); // ✅ fixed name
        var collection = db.GetCollection<BsonDocument>("Disasters");

        var documents = collection.Find(new BsonDocument()).ToList();

        foreach (var doc in documents)
{
    Reports.Add(new Disaster
    {
        Id = doc.GetValue("_id").ToString(),
        Type = doc.Contains("Type") && !doc["Type"].IsBsonNull ? doc["Type"].ToString() : "Unknown",
        Location = doc.Contains("Location") && !doc["Location"].IsBsonNull ? doc["Location"].ToString() : "Unknown",
        Description = doc.Contains("Description") && !doc["Description"].IsBsonNull ? doc["Description"].ToString() : "No description",
        Status = doc.Contains("Status") && !doc["Status"].IsBsonNull ? doc["Status"].ToString() : "Pending",
        ReportedAt = doc.TryGetValue("DateReported", out var dateValue) && dateValue.IsValidDateTime ? dateValue.ToUniversalTime() : DateTime.Now,
        ImagePath = doc.Contains("ImagePath") && !doc["ImagePath"].IsBsonNull ? doc["ImagePath"].ToString() : "",
        SubmittedBy = doc.Contains("SubmittedBy") && !doc["SubmittedBy"].IsBsonNull ? doc["SubmittedBy"].ToString() : "Unknown"
    });
}

    }
}
