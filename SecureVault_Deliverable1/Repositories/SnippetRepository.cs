using System;
using System.Collections.Generic;
using System.Linq;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public class SnippetRepository : ISnippetRepository
    {
        private static List<Snippet> _snippets = new List<Snippet>
        {
            new Snippet
            {
                Id = 1,
                Title = "Sample C# Connection String",
                CodeContent = "Server=localhost;Database=VaultDB;Trusted_Connection=True;",
                ExpiryOption = "24 Hours",
                OwnerEmail = "admin@pucit.edu.pk",
                CreatedAt = DateTime.Now.AddHours(-2)
            }
        };

        private static int _nextId = 2;

        public List<Snippet> GetAllSnippets()
        {
            return _snippets;
        }

        public List<Snippet> GetSnippetsByOwner(string email)
        {
            return _snippets.Where(s => s.OwnerEmail == email).ToList();
        }

        public void AddSnippet(Snippet snippet)
        {
            snippet.Id = _nextId++;
            snippet.CreatedAt = DateTime.Now;
            _snippets.Add(snippet);
        }

        public void DeleteSnippet(int id)
        {
            var item = _snippets.FirstOrDefault(s => s.Id == id);
            if (item != null)
            {
                _snippets.Remove(item);
            }
        }
    }
}