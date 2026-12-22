using Microsoft.AspNetCore.Mvc;
using SecureVault_Deliverable1.Models;
using SecureVault_Deliverable1.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SecureVault_Deliverable1.ViewComponents
{
    public class VaultStatsViewComponent : ViewComponent
    {
        private readonly IRepository<Snippet> _snippetRepo;

        public VaultStatsViewComponent(IRepository<Snippet> snippetRepo)
        {
            _snippetRepo = snippetRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var all = await _snippetRepo.GetAllAsync();
            var now = DateTime.UtcNow;
            var active = all.Where(s => s.ExpiresAt == null || s.ExpiresAt > now).ToList();

            ViewBag.TotalActive = active.Count;
            ViewBag.PublicCount = active.Count(s => s.IsPublic);
            ViewBag.PrivateCount = active.Count(s => !s.IsPublic);

            return View();
        }
    }
}