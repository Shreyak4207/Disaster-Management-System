using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DisasterMgmtSystem.Models;
using DisasterMgmtSystem.Data;
using MongoDB.Driver;


public class NearbyAlertsModel : PageModel
{
    private readonly MongoDBContext _db;

    public NearbyAlertsModel(MongoDBContext db)
    {
        _db = db;
    }

    [BindProperty]
    public string SearchArea { get; set; }

    public List<Disaster> Alerts { get; set; }

    public void OnGet()
    {
        Alerts = null;
    }

    public void OnPost()
    {
        if (!string.IsNullOrEmpty(SearchArea))
        {
            Alerts = _db.Disasters.Find(d => d.Location.ToLower().Contains(SearchArea.ToLower())).ToList();
        }
        else
        {
            Alerts = new List<Disaster>();
        }
    }
}