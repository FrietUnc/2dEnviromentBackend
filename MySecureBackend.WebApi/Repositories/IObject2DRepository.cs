using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public interface IObject2DRepository
    {
        Task<IEnumerable<Object2D>> SelectAsync();
        Task<Object2D?> SelectAsync(Guid id);
        Task<IEnumerable<Object2D>> SelectByEnvironmentIdAsync(Guid environment2DId);
        Task InsertAsync(Object2D obj);
        Task UpdateAsync(Object2D obj);
        Task DeleteAsync(Guid id);
    }
}