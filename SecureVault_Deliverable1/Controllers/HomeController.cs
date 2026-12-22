using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using SecureVault_Deliverable1.Data;
using SecureVault_Deliverable1.Hubs;
using SecureVault_Deliverable1.Models;
using SecureVault_Deliverable1.Repositories;
using SecureVault_Deliverable1.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureVault_Deliverable1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Snippet> _snippetRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IAccessLogRepository _logRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCache _cache;
        private readonly IHubContext<NotificationHub> _hubContext;

        private const string PublicCacheKey = "PublicSnippetsCache";

        public HomeController(
            IRepository<Snippet> snippetRepo,
            ICategoryRepository categoryRepo,
            IAccessLogRepository logRepo,
            UserManager<ApplicationUser> userManager,
            IMemoryCache cache,
            IHubContext<NotificationHub> hubContext)
        {
            _snippetRepo = snippetRepo;
            _categoryRepo = categoryRepo;
            _logRepo = logRepo;
            _userManager = userManager;
            _cache = cache;
            _hubContext = hubContext;
        }

        public IActionResult Index() => View();
        public IActionResult About() => View();

        [Authorize]
        public async Task<IActionResult> OwnerHome()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return RedirectToAction("ViewerHome");

            string email = currentUser.Email ?? "";
            var allSnippets = await _snippetRepo.GetAllAsync();
            var mySnippets = allSnippets
                .Where(s => s.OwnerEmail == email)
                .OrderByDescending(s => s.Id)
                .ToList();

            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            ViewBag.LastCreatedTitle = HttpContext.Session.GetString("LastCreatedTitle");

            var vm = new DashboardViewModel
            {
                MySnippets = mySnippets,
                WelcomeMessage = $"Welcome, {currentUser.FullName}"
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateSnippetAjax(
            string title,
            string codeContent,
            string expiryOption,
            int categoryId,
            bool isPublic = true)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Json(new { success = false, message = "Unauthorized." });

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(codeContent))
                return Json(new { success = false, message = "Title and Code are required!" });

            var snippet = new Snippet
            {
                Title = title,
                CodeContent = codeContent,
                ExpiryOption = expiryOption,
                CategoryId = categoryId,
                OwnerEmail = currentUser.Email ?? "",
                IsPublic = isPublic,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiryOption switch
                {
                    "1 Hour" => DateTime.UtcNow.AddHours(1),
                    "24 Hours" => DateTime.UtcNow.AddHours(24),
                    "7 Days" => DateTime.UtcNow.AddDays(7),
                    _ => null // "Burn on Read"
                },
                // Sirf Private snippets ke liye Share Token generate hoga
                ShareToken = isPublic
                    ? string.Empty
                    : Guid.NewGuid().ToString("N").Substring(0, 10)
            };

            await _snippetRepo.AddAsync(snippet);
            await _snippetRepo.SaveAsync();

            // 1. Session update
            HttpContext.Session.SetString("LastCreatedTitle", snippet.Title);

            // 2. Cache clear
            _cache.Remove(PublicCacheKey);

            // 3. Simple SignalR notification (sirf Public snippet ke liye)
            if (snippet.IsPublic)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"New public snippet added: {snippet.Title}");
            }

            return Json(new
            {
                success = true,
                message = isPublic
                    ? "Snippet saved successfully!"
                    : $"Private snippet saved! Share Token: {snippet.ShareToken}",
                token = snippet.ShareToken,
                isPublic = snippet.IsPublic
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteSnippetAjax(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Json(new { success = false });

            var snippet = await _snippetRepo.GetByIdAsync(id);
            if (snippet != null && snippet.OwnerEmail == currentUser.Email)
            {
                _snippetRepo.Delete(snippet);
                await _snippetRepo.SaveAsync();
                _cache.Remove(PublicCacheKey);
            }

            return Json(new { success = true });
        }

        // Open Access (No Login Required for Viewers)
        [AllowAnonymous]
        public async Task<IActionResult> ViewerHome()
        {
            if (!_cache.TryGetValue(PublicCacheKey, out List<Snippet> publicSnippets))
            {
                var all = await _snippetRepo.GetAllAsync();
                var now = DateTime.UtcNow;

                publicSnippets = all
                    .Where(s => s.IsPublic && (s.ExpiresAt == null || s.ExpiresAt > now))
                    .OrderByDescending(s => s.Id)
                    .ToList();

                // 30 seconds ke liye memory cache
                _cache.Set(PublicCacheKey, publicSnippets, TimeSpan.FromSeconds(30));
            }

            return View(publicSnippets);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SearchSnippetsAjax(string keyword)
        {
            var all = await _snippetRepo.GetAllAsync();
            var now = DateTime.UtcNow;

            var publicSnippets = all
                .Where(s => s.IsPublic && (s.ExpiresAt == null || s.ExpiresAt > now));

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                publicSnippets = publicSnippets
                    .Where(s => s.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            return PartialView("_SnippetListPartial", publicSnippets.OrderByDescending(s => s.Id).ToList());
        }

        // Private Snippet Token Unlock (No Login Required)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> UnlockByToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return Json(new { success = false, message = "Please enter a share token." });

            var all = await _snippetRepo.GetAllAsync();
            var snippet = all.FirstOrDefault(s => !s.IsPublic && s.ShareToken == token.Trim());

            if (snippet == null)
                return Json(new { success = false, message = "Invalid token or snippet already burned." });

            if (snippet.ExpiresAt != null && snippet.ExpiresAt <= DateTime.UtcNow)
            {
                _snippetRepo.Delete(snippet);
                await _snippetRepo.SaveAsync();
                return Json(new { success = false, message = "This snippet has expired." });
            }

            string code = snippet.CodeContent;
            string title = snippet.Title;
            string expiry = snippet.ExpiryOption;

            if (snippet.ExpiryOption == "Burn on Read")
            {
                _snippetRepo.Delete(snippet);
                await _snippetRepo.SaveAsync();
            }

            return Json(new { success = true, title, content = code, expiry });
        }

        // Burn on Read AJAX Action (Public Snippets, No Login Required)
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ReadAndBurnAjax(int id)
        {
            var snippet = await _snippetRepo.GetByIdAsync(id);
            if (snippet == null)
                return Json(new { success = false, message = "Snippet already burned or not found!" });

            if (snippet.ExpiresAt != null && snippet.ExpiresAt <= DateTime.UtcNow)
            {
                _snippetRepo.Delete(snippet);
                await _snippetRepo.SaveAsync();
                _cache.Remove(PublicCacheKey);
                return Json(new { success = false, message = "This snippet has expired!" });
            }

            string viewer = User.Identity?.Name ?? "Anonymous Viewer";
            await _logRepo.LogAccessAsync(id, viewer);

            string code = snippet.CodeContent;

            if (snippet.ExpiryOption == "Burn on Read")
            {
                _snippetRepo.Delete(snippet);
                await _snippetRepo.SaveAsync();
                _cache.Remove(PublicCacheKey);
            }

            return Json(new { success = true, codeContent = code });
        }
    }
}