using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

public class SettingsController : Controller
{
    private const string ThresholdKey = "CriticalThreshold";

    [HttpGet]
    public IActionResult Index()
    {
        int current = HttpContext.Session.GetInt32(ThresholdKey) ?? 10; 
        return View(new Settings { CriticalThreshold = current });
    }

    [HttpPost]
    public IActionResult Index(Settings model)
    {
        if (ModelState.IsValid)
        {
            HttpContext.Session.SetInt32(ThresholdKey, model.CriticalThreshold);
            TempData["Message"] = "Settings saved!";
        }
        return View(model);
    }

    public static int GetThreshold(HttpContext context)
    {
        return context.Session.GetInt32(ThresholdKey) ?? 5;
    }
}
