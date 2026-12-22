using Microsoft.EntityFrameworkCore;
using SecureVault_Deliverable1.Data;
using SecureVault_Deliverable1.Models;
using SecureVault_Deliverable1.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SecureVault.Tests
{
    public class SnippetRepositoryTests
    {
        // Helper method: har test ke liye ek fresh In-Memory Database banata hai
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddAndGetById_ShouldSaveAndReturnSnippet()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new Repository<Snippet>(context);
            var snippet = new Snippet
            {
                Title = "Test Snippet",
                CodeContent = "Console.WriteLine(\"Hello\");",
                ExpiryOption = "24 Hours",
                CategoryId = 1,
                OwnerEmail = "owner@test.com",
                ShareToken = "",
                IsPublic = true,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            await repo.AddAsync(snippet);
            await repo.SaveAsync();
            var saved = await repo.GetByIdAsync(snippet.Id);

            // Assert
            Assert.NotNull(saved);
            Assert.Equal("Test Snippet", saved.Title);
            Assert.True(saved.IsPublic);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllSavedSnippets()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new Repository<Snippet>(context);
            await repo.AddAsync(new Snippet { Title = "S1", CodeContent = "Code 1", ExpiryOption = "1 Hour", CategoryId = 1, OwnerEmail = "a@test.com", ShareToken = "", IsPublic = true, CreatedAt = DateTime.UtcNow });
            await repo.AddAsync(new Snippet { Title = "S2", CodeContent = "Code 2", ExpiryOption = "7 Days", CategoryId = 1, OwnerEmail = "a@test.com", ShareToken = "abc123", IsPublic = false, CreatedAt = DateTime.UtcNow });
            await repo.SaveAsync();

            // Act
            var all = await repo.GetAllAsync();

            // Assert
            Assert.Equal(2, all.Count());
        }

        [Fact]
        public async Task Delete_ShouldRemoveSnippetFromDatabase()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new Repository<Snippet>(context);
            var snippet = new Snippet
            {
                Title = "Delete Me",
                CodeContent = "Temp code",
                ExpiryOption = "Burn on Read",
                CategoryId = 1,
                OwnerEmail = "owner@test.com",
                ShareToken = "",
                IsPublic = true,
                CreatedAt = DateTime.UtcNow
            };
            await repo.AddAsync(snippet);
            await repo.SaveAsync();

            // Act
            repo.Delete(snippet);
            await repo.SaveAsync();
            var deleted = await repo.GetByIdAsync(snippet.Id);

            // Assert
            Assert.Null(deleted);
        }
    }
}