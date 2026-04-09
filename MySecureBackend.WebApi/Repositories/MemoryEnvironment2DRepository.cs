using MySecureBackend.WebApi.Models;
using System.Linq;
using System.Collections.Generic;

namespace MySecureBackend.WebApi.Repositories
{
    public class MemoryEnvironment2DRepository : IEnvironment2DRepository
    {
        private static List<Environment2D> environments = new List<Environment2D>();

        public Task<IEnumerable<Environment2D>> SelectAsync(string ownerUserId)
        {
            return Task.FromResult(environments.Where(e => e.OwnerUserId == ownerUserId).AsEnumerable());
        }

        public Task<Environment2D?> SelectAsync(Guid id, string ownerUserId)
        {
            return Task.FromResult(environments.SingleOrDefault(e => e.Id == id && e.OwnerUserId == ownerUserId));
        }

        public Task InsertAsync(Environment2D environment)
        {
            environments.Add(environment);
            return Task.CompletedTask;
        }

        public async Task UpdateAsync(Environment2D environment)
        {
            await DeleteAsync(environment.Id, environment.OwnerUserId);
            await InsertAsync(environment);
        }

        public Task DeleteAsync(Guid id, string ownerUserId)
        {
            var env = environments.Single(e => e.Id == id && e.OwnerUserId == ownerUserId);
            environments.Remove(env);
            return Task.CompletedTask;
        }
    }
}
