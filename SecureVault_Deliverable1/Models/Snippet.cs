using System;

namespace SecureVault_Deliverable1.Models
{
    public class Snippet
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CodeContent { get; set; }
        public string ExpiryOption { get; set; }
        public int CategoryId { get; set; }
        public string OwnerEmail { get; set; }
        public string ShareToken { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsPublic { get; set; } = true; // true = Public, false = Private
        public DateTime? ExpiresAt { get; set; } // null means "Burn on Read"
    }
}