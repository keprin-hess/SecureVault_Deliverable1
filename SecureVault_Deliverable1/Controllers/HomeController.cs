using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureVault_Deliverable1.Models;
using SecureVault_Deliverable1.Repositories;
using SecureVault_Deliverable1.ViewModels;

namespace SecureVault_Deliverable1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISnippetRepository _repo;

        public HomeController(ISnippetRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [Authorize]
        public IActionResult OwnerHome()
        {
            string userEmail = User.Identity?.Name ?? "student@pucit.edu.pk";
            var snippets = _repo.GetSnippetsByOwner(userEmail);

            var viewModel = new DashboardViewModel
            {
                MySnippets = snippets,
                WelcomeMessage = "Welcome, " + userEmail
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateSnippet(string Title, string CodeContent, string ExpiryOption)
        {
            var snippet = new Snippet
            {
                Title = Title,
                CodeContent = CodeContent,
                ExpiryOption = ExpiryOption,
                OwnerEmail = User.Identity?.Name ?? "student@pucit.edu.pk"
            };

            _repo.AddSnippet(snippet);
            return RedirectToAction("OwnerHome");
        }

        [HttpPost]
        [Authorize]
        public IActionResult DeleteSnippet(int id)
        {
            _repo.DeleteSnippet(id);
            return RedirectToAction("OwnerHome");
        }

        public IActionResult ViewerHome()
        {
            var allSnippets = _repo.GetAllSnippets();
            return View(allSnippets);
        }
    }
}