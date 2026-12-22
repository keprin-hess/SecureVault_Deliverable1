using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureVault_Deliverable1.Data;
using SecureVault_Deliverable1.Models;
using SecureVault_Deliverable1.Repositories;
using SecureVault_Deliverable1.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SecureVault_Deliverable1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISnippetRepository _snippetRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IAccessLogRepository _logRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ISnippetRepository snippetRepo,
            ICategoryRepository categoryRepo,
            IAccessLogRepository logRepo,
            UserManager<ApplicationUser> userManager)
        {
            _snippetRepo = snippetRepo;
            _categoryRepo = categoryRepo;
            _logRepo = logRepo;
            _userManager = userManager;
        }

        public IActionResult Index() => View();
        public IActionResult About() => View();

        [Authorize]
        public async Task<IActionResult> OwnerHome()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || currentUser.AccountRole != "Owner")
            {
                TempData["AccessError"] = "Access Denied: Only 'Owner' accounts can create or manage snippets.";
                return RedirectToAction("ViewerHome");
            }

            string email = currentUser.Email ?? "";
            var snippets = await _snippetRepo.GetByOwnerAsync(email);
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();

            var vm = new DashboardViewModel
            {
                MySnippets = snippets.ToList(),
                WelcomeMessage = $"Welcome, {currentUser.FullName} ({currentUser.AccountRole})"
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateSnippetAjax(string title, string codeContent, string expiryOption, int categoryId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || currentUser.AccountRole != "Owner")
                return Json(new { success = false, message = "Unauthorized: Only Owners can create snippets." });

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(codeContent))
                return Json(new { success = false, message = "Title and Code are required!" });

            var snippet = new Snippet
            {
                Title = title,
                CodeContent = codeContent,
                ExpiryOption = expiryOption,
                CategoryId = categoryId,
                OwnerEmail = currentUser.Email
            };

            await _snippetRepo.AddAsync(snippet);
            return Json(new { success = true, message = "Snippet saved via AJAX!" });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteSnippetAjax(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || currentUser.AccountRole != "Owner")
                return Json(new { success = false });

            await _snippetRepo.DeleteAsync(id);
            return Json(new { success = true });
        }

        [Authorize]
        public async Task<IActionResult> ViewerHome()
        {
            var allSnippets = await _snippetRepo.GetAllAsync();
            return View(allSnippets.ToList());
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> SearchSnippetsAjax(string keyword)
        {
            var all = await _snippetRepo.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                all = all.Where(s => s.Title.Contains(keyword, System.StringComparison.OrdinalIgnoreCase));
            }
            return PartialView("_SnippetListPartial", all.ToList());
        }

        // Burn on Read AJAX Action
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ReadAndBurnAjax(int id)
        {
            var snippet = await _snippetRepo.GetByIdAsync(id);
            if (snippet == null)
                return Json(new { success = false, message = "Snippet already burned or not found!" });

            string viewer = User.Identity?.Name ?? "Authenticated User";
            await _logRepo.LogAccessAsync(id, viewer);

            string code = snippet.CodeContent;

            if (snippet.ExpiryOption == "Burn on Read")
            {
                await _snippetRepo.DeleteAsync(id);
            }

            return Json(new { success = true, codeContent = code });
        }
    }
}