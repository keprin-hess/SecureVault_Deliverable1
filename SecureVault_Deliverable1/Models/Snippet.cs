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
        public DateTime CreatedAt { get; set; }
    }
}