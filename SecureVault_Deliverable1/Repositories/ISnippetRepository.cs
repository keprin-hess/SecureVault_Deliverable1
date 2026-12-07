using System.Collections.Generic;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public interface ISnippetRepository
    {
        List<Snippet> GetAllSnippets();
        List<Snippet> GetSnippetsByOwner(string email);
        void AddSnippet(Snippet snippet);
        void DeleteSnippet(int id);
    }
}