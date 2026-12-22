using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SecureVault_Deliverable1.Models;

namespace SecureVault_Deliverable1.Repositories
{
    public class AccessLogRepository : IAccessLogRepository
    {
        private readonly string _conn;
        public AccessLogRepository(IConfiguration config) => _conn = config.GetConnectionString("DefaultConnection");

        public async Task LogAccessAsync(int snippetId, string viewedBy)
        {
            using IDbConnection db = new SqlConnection(_conn);
            await db.ExecuteAsync("INSERT INTO AccessLogs (SnippetId, ViewedBy) VALUES (@SnippetId, @ViewedBy)",
                new { SnippetId = snippetId, ViewedBy = viewedBy });
        }

        public async Task<IEnumerable<AccessLog>> GetLogsBySnippetAsync(int snippetId)
        {
            using IDbConnection db = new SqlConnection(_conn);
            return await db.QueryAsync<AccessLog>("SELECT * FROM AccessLogs WHERE SnippetId = @SnippetId ORDER BY ViewedAt DESC",
                new { SnippetId = snippetId });
        }
    }
}