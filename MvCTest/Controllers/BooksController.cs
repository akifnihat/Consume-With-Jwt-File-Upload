using Microsoft.AspNetCore.Mvc;
using MvCTest.Models;
using System.Text.Json;

namespace MvCTest.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IHttpClientFactory httpClientFactory, ILogger<BooksController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var resp = await client.GetAsync("api/books");
            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to load books";
                return View(Array.Empty<Book>());
            }
            var parsed = JsonSerializer.Deserialize<ApiResponse<IEnumerable<Book>>>(await resp.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(parsed?.Data ?? Array.Empty<Book>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new BookCreateViewModel();
            await PopulateCategories(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategories(vm);
                return View(vm);
            }
            var client = _httpClientFactory.CreateClient("Api");
            AccountController.AttachToken(client, HttpContext.Session);

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(vm.Title), "Title");
            form.Add(new StringContent(vm.Author), "Author");
            form.Add(new StringContent(vm.CategoryId.ToString()), "CategoryId");
            if (vm.Image != null)
            {
                var stream = vm.Image.OpenReadStream();
                form.Add(new StreamContent(stream), "Image", vm.Image.FileName);
            }
            var resp = await client.PostAsync("api/books", form);
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Create failed (are you logged in?)");
                await PopulateCategories(vm);
                return View(vm);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategories(BookCreateViewModel vm)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var resp = await client.GetAsync("api/categories");
            if (resp.IsSuccessStatusCode)
            {
                var parsed = JsonSerializer.Deserialize<ApiResponse<IEnumerable<Category>>>(await resp.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                vm.Categories = parsed?.Data ?? Array.Empty<Category>();
            }
        }
    }
}
