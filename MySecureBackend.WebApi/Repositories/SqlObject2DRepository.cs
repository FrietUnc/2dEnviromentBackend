using Dapper;
using Microsoft.Data.SqlClient;
using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public class SqlObject2DRepository : IObject2DRepository
    {
        private readonly string _sqlConnectionString;

        public SqlObject2DRepository(string sqlConnectionString)
        {
            _sqlConnectionString = sqlConnectionString;
        }

        public async Task<IEnumerable<Object2D>> SelectAsync(string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT o.Id, o.PrefabId, o.PositionX, o.PositionY, o.SortingLayer, o.Environment2DId
                         FROM Object2D o
                         INNER JOIN Environment2D e ON e.Id = o.Environment2DId
                         WHERE e.OwnerUserId = @OwnerUserId
                         """;

            return await connection.QueryAsync<Object2D>(sql, new { OwnerUserId = ownerUserId });
        }

        public async Task<Object2D?> SelectAsync(Guid id, string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT o.Id, o.PrefabId, o.PositionX, o.PositionY, o.SortingLayer, o.Environment2DId
                         FROM Object2D o
                         INNER JOIN Environment2D e ON e.Id = o.Environment2DId
                         WHERE o.Id = @Id
                         AND e.OwnerUserId = @OwnerUserId
                         """;

            return await connection.QuerySingleOrDefaultAsync<Object2D>(sql, new { Id = id, OwnerUserId = ownerUserId });
        }

        public async Task<IEnumerable<Object2D>> SelectByEnvironmentIdAsync(Guid environment2DId, string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT o.Id, o.PrefabId, o.PositionX, o.PositionY, o.SortingLayer, o.Environment2DId
                         FROM Object2D o
                         INNER JOIN Environment2D e ON e.Id = o.Environment2DId
                         WHERE o.Environment2DId = @Environment2DId
                         AND e.OwnerUserId = @OwnerUserId
                         """;

            return await connection.QueryAsync<Object2D>(sql, new { Environment2DId = environment2DId, OwnerUserId = ownerUserId });
        }

        public async Task<bool> EnvironmentBelongsToUserAsync(Guid environment2DId, string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT COUNT(1)
                         FROM Environment2D
                         WHERE Id = @Environment2DId
                         AND OwnerUserId = @OwnerUserId
                         """;

            var count = await connection.ExecuteScalarAsync<int>(sql, new { Environment2DId = environment2DId, OwnerUserId = ownerUserId });
            return count > 0;
        }

        public async Task InsertAsync(Object2D obj)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         INSERT INTO Object2D
                         (Id, PrefabId, PositionX, PositionY, SortingLayer, Environment2DId)
                         VALUES
                         (@Id, @PrefabId, @PositionX, @PositionY, @SortingLayer, @Environment2DId)
                         """;

            await connection.ExecuteAsync(sql, obj);
        }

        public async Task UpdateAsync(Object2D obj)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         UPDATE Object2D
                         SET PrefabId = @PrefabId,
                             PositionX = @PositionX,
                             PositionY = @PositionY,
                             SortingLayer = @SortingLayer,
                             Environment2DId = @Environment2DId
                         WHERE Id = @Id
                         """;

            await connection.ExecuteAsync(sql, obj);
        }

        public async Task DeleteAsync(Guid id)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         DELETE FROM Object2D
                         WHERE Id = @Id
                         """;

            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
