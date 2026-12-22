using System.Collections.Generic;
using System.Threading.Tasks;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public interface ISnippetRepository
    {
        Task<IEnumerable<Snippet>> GetAllAsync();
        Task<IEnumerable<Snippet>> GetByOwnerAsync(string email);
        Task<Snippet> GetByIdAsync(int id);
        Task AddAsync(Snippet snippet);
        Task DeleteAsync(int id);
    }
}