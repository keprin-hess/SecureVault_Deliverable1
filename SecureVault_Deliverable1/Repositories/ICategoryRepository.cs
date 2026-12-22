using System.Collections.Generic;
using System.Threading.Tasks;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<SnippetCategory>> GetAllCategoriesAsync();
    }
}