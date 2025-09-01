using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProductController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("StokApi");
        }

        public async Task<IActionResult> Index(
            string? searchColumn = null,
            string? searchText = null,
            string? sortColumn = null,
            bool ascending = true)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(searchColumn) && !string.IsNullOrEmpty(searchText))
                {
                    queryParams.Add($"searchColumn={searchColumn}");
                    queryParams.Add($"searchText={searchText}");
                }

                if (!string.IsNullOrEmpty(sortColumn))
                {
                    queryParams.Add($"sortColumn={sortColumn}");
                    queryParams.Add($"ascending={ascending.ToString().ToLower()}");
                }

                string url = "GetAll";
                if (queryParams.Count > 0)
                {
                    url += "?" + string.Join("&", queryParams);
                }

                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var products = await response.Content.ReadFromJsonAsync<List<Product>>();

                    ViewBag.CurrentSortColumn = sortColumn;
                    ViewBag.Ascending = ascending;

                    ViewBag.SearchColumn = searchColumn;
                    ViewBag.SearchText = searchText;

                    return View(products ?? new List<Product>());
                }
                else
                {
                    return View(new List<Product>());
                }
            }
            catch
            {
                return View(new List<Product>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] Product product)
        {
            var response = await _httpClient.PostAsJsonAsync("Create", product);
            if (response.IsSuccessStatusCode)
            {
                return Json(product);
            }
            return BadRequest("Ekleme başarısız");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"Delete?id={id}");
            if (response.IsSuccessStatusCode)
                return Ok();
            return BadRequest("Silme başarısız");
        }

        [HttpPut]
        public async Task<IActionResult> EditAjax(int id, [FromBody] Product product)
        {
            if (id != product.Id) return BadRequest();

            var response = await _httpClient.PutAsJsonAsync($"Update?id={id}", product);
            if (response.IsSuccessStatusCode)
                return Ok();

            return StatusCode((int)response.StatusCode, "Update failed");
        }
    }
}