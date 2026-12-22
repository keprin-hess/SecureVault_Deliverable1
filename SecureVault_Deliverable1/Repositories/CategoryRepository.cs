using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly string _conn;
        public CategoryRepository(IConfiguration config) => _conn = config.GetConnectionString("DefaultConnection");

        public async Task<IEnumerable<SnippetCategory>> GetAllCategoriesAsync()
        {
            using IDbConnection db = new SqlConnection(_conn);
            return await db.QueryAsync<SnippetCategory>("SELECT * FROM SnippetCategories");
        }
    }
}