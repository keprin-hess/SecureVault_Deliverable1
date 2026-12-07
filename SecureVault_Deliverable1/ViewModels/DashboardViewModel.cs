using System.Collections.Generic;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.ViewModels
{
    public class DashboardViewModel
    {
        public List<Snippet> MySnippets { get; set; }
        public string WelcomeMessage { get; set; }
    }
}