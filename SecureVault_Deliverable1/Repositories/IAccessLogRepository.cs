using System.Collections.Generic;
using System.Threading.Tasks;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public interface IAccessLogRepository
    {
        Task LogAccessAsync(int snippetId, string viewedBy);
        Task<IEnumerable<AccessLog>> GetLogsBySnippetAsync(int snippetId);
    }
}