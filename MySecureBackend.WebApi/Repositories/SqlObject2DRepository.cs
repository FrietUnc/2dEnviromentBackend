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

        public async Task<IEnumerable<Object2D>> SelectAsync()
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, PrefabId, PositionX, PositionY, SortingLayer, Environment2DId
                         FROM Object2D
                         """;

            return await connection.QueryAsync<Object2D>(sql);
        }

        public async Task<Object2D?> SelectAsync(Guid id)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, PrefabId, PositionX, PositionY, SortingLayer, Environment2DId
                         FROM Object2D
                         WHERE Id = @Id
                         """;

            return await connection.QuerySingleOrDefaultAsync<Object2D>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Object2D>> SelectByEnvironmentIdAsync(Guid environment2DId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, PrefabId, PositionX, PositionY, SortingLayer, Environment2DId
                         FROM Object2D
                         WHERE Environment2DId = @Environment2DId
                         """;

            return await connection.QueryAsync<Object2D>(sql, new { Environment2DId = environment2DId });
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