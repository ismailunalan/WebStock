using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly int _criticalThreshold;

        public HomeController(IHttpClientFactory factory, IConfiguration config)
        {
            _httpClient = factory.CreateClient("StokApi");
            _criticalThreshold = config.GetValue<int>("StockSettings:CriticalThreshold");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("GetAll");
            if (!response.IsSuccessStatusCode)
                return View(new DashboardViewModel());

            var products = await response.Content.ReadFromJsonAsync<List<Product>>() ?? new();

            int totalProducts = products.Count;
            decimal totalValue = products.Sum(p => p.Quantity * p.Price);
            var mostStocked = products.OrderByDescending(p => p.Quantity).FirstOrDefault();

            int threshold = HttpContext.Session.GetInt32("CriticalThreshold") ?? 10;
            var criticalProducts = products.Where(p => p.Quantity < threshold).ToList();

            var vm = new DashboardViewModel
            {
                TotalProducts = totalProducts,
                TotalValue = totalValue,
                MostStocked = mostStocked,
                CriticalProducts = criticalProducts,
                CriticalThreshold = threshold
            };

            return View(vm);
        }
    }

    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public decimal TotalValue { get; set; }
        public Product? MostStocked { get; set; }
        public List<Product> CriticalProducts { get; set; } = new();
        public int CriticalThreshold { get; set; }
    }
}
