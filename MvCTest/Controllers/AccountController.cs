using Microsoft.AspNetCore.Mvc;
using MvCTest.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MvCTest.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AccountController> _logger;
        private const string SessionTokenKey = "JWT";

        public AccountController(IHttpClientFactory httpClientFactory, ILogger<AccountController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var client = _httpClientFactory.CreateClient("Api");
            var payload = JsonSerializer.Serialize(new { username = model.Username, password = model.Password });
            var resp = await client.PostAsync("api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Login failed");
                return View(model);
            }
            var body = await resp.Content.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<ApiResponse<string>>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (parsed?.Success == true && !string.IsNullOrEmpty(parsed.Data))
            {
                HttpContext.Session.SetString(SessionTokenKey, parsed.Data);
                return RedirectToAction("Index", "Books");
            }
            ModelState.AddModelError(string.Empty, parsed?.Message ?? "Login failed");
            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SessionTokenKey);
            return RedirectToAction("Index", "Home");
        }

        public static void AttachToken(HttpClient client, ISession session)
        {
            var token = session.GetString(SessionTokenKey);
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
