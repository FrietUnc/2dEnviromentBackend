using MySecureBackend.WebApi.Models;
using System.Linq;
using System.Collections.Generic;

namespace MySecureBackend.WebApi.Repositories
{
    public class MemoryEnvironment2DRepository : IEnvironment2DRepository
    {
        private static List<Environment2D> environments = new List<Environment2D>();

        public Task<IEnumerable<Environment2D>> SelectAsync()
        {
            return Task.FromResult(environments.AsEnumerable());
        }

        public Task<Environment2D?> SelectAsync(Guid id)
        {
            return Task.FromResult(environments.SingleOrDefault(e => e.Id == id));
        }

        public Task InsertAsync(Environment2D environment)
        {
            environments.Add(environment);
            return Task.CompletedTask;
        }

        public async Task UpdateAsync(Environment2D environment)
        {
            await DeleteAsync(environment.Id);
            await InsertAsync(environment);
        }

        public Task DeleteAsync(Guid id)
        {
            var env = environments.Single(e => e.Id == id);
            environments.Remove(env);
            return Task.CompletedTask;
        }
    }
}