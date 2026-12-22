using System;

namespace SecureVault_Deliverable1.Models
{
    public class AccessLog
    {
        public int Id { get; set; }
        public int SnippetId { get; set; }
        public string ViewedBy { get; set; }
        public DateTime ViewedAt { get; set; }
    }
}