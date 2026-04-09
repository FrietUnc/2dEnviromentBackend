using MySecureBackend.WebApi.Models;
using System.Collections.Generic;

namespace MySecureBackend.WebApi.Repositories
{
    public interface IEnvironment2DRepository
    {
        Task<IEnumerable<Environment2D>> SelectAsync(string ownerUserId);
        Task<Environment2D?> SelectAsync(Guid id, string ownerUserId);
        Task InsertAsync(Environment2D environment);
        Task UpdateAsync(Environment2D environment);
        Task DeleteAsync(Guid id, string ownerUserId);
    }
}
