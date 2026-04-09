using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public interface IObject2DRepository
    {
        Task<IEnumerable<Object2D>> SelectAsync(string ownerUserId);
        Task<Object2D?> SelectAsync(Guid id, string ownerUserId);
        Task<IEnumerable<Object2D>> SelectByEnvironmentIdAsync(Guid environment2DId, string ownerUserId);
        Task<bool> EnvironmentBelongsToUserAsync(Guid environment2DId, string ownerUserId);
        Task InsertAsync(Object2D obj);
        Task UpdateAsync(Object2D obj);
        Task DeleteAsync(Guid id);
    }
}
