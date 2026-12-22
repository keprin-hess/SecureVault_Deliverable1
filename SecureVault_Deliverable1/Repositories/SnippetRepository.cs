using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public class SnippetRepository : ISnippetRepository
    {
        private readonly string _conn;
        public SnippetRepository(IConfiguration config) => _conn = config.GetConnectionString("DefaultConnection");

        public async Task<IEnumerable<Snippet>> GetAllAsync()
        {
            using IDbConnection db = new SqlConnection(_conn);
            return await db.QueryAsync<Snippet>("SELECT * FROM Snippets ORDER BY CreatedAt DESC");
        }

        public async Task<IEnumerable<Snippet>> GetByOwnerAsync(string email)
        {
            using IDbConnection db = new SqlConnection(_conn);
            return await db.QueryAsync<Snippet>("SELECT * FROM Snippets WHERE OwnerEmail = @Email ORDER BY CreatedAt DESC", new { Email = email });
        }

        public async Task<Snippet> GetByIdAsync(int id)
        {
            using IDbConnection db = new SqlConnection(_conn);
            return await db.QueryFirstOrDefaultAsync<Snippet>("SELECT * FROM Snippets WHERE Id = @Id", new { Id = id });
        }

        public async Task AddAsync(Snippet s)
        {
            s.ShareToken = Guid.NewGuid().ToString("N").Substring(0, 10);
            using IDbConnection db = new SqlConnection(_conn);
            string sql = @"INSERT INTO Snippets (Title, CodeContent, ExpiryOption, CategoryId, OwnerEmail, ShareToken) 
                           VALUES (@Title, @CodeContent, @ExpiryOption, @CategoryId, @OwnerEmail, @ShareToken)";
            await db.ExecuteAsync(sql, s);
        }

        public async Task DeleteAsync(int id)
        {
            using IDbConnection db = new SqlConnection(_conn);
            await db.ExecuteAsync("DELETE FROM Snippets WHERE Id = @Id", new { Id = id });
        }
    }
}