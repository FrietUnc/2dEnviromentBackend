using Dapper;
using Microsoft.Data.SqlClient;
using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public class SqlEnvironment2DRepository : IEnvironment2DRepository
    {
        private readonly string _sqlConnectionString;

        public SqlEnvironment2DRepository(string sqlConnectionString)
        {
            _sqlConnectionString = sqlConnectionString;
        }

        public async Task<IEnumerable<Environment2D>> SelectAsync(string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, Name, OwnerUserId, MaxHeight, MaxLength
                         FROM Environment2D
                         WHERE OwnerUserId = @OwnerUserId
                         """;

            return await connection.QueryAsync<Environment2D>(sql, new { OwnerUserId = ownerUserId });
        }

        public async Task<Environment2D?> SelectAsync(Guid id, string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, Name, OwnerUserId, MaxHeight, MaxLength
                         FROM Environment2D
                         WHERE Id = @Id
                         AND OwnerUserId = @OwnerUserId
                         """;

            return await connection.QuerySingleOrDefaultAsync<Environment2D>(sql, new { Id = id, OwnerUserId = ownerUserId });
        }

        public async Task InsertAsync(Environment2D environment)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         INSERT INTO Environment2D (Id, Name, OwnerUserId, MaxHeight, MaxLength)
                         VALUES (@Id, @Name, @OwnerUserId, @MaxHeight, @MaxLength)
                         """;

            await connection.ExecuteAsync(sql, environment);
        }

        public async Task UpdateAsync(Environment2D environment)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         UPDATE Environment2D
                         SET Name = @Name,
                             OwnerUserId = @OwnerUserId,
                             MaxHeight = @MaxHeight,
                             MaxLength = @MaxLength
                         WHERE Id = @Id
                         AND OwnerUserId = @OwnerUserId
                         """;

            await connection.ExecuteAsync(sql, environment);
        }

        public async Task DeleteAsync(Guid id, string ownerUserId)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         DELETE FROM Environment2D
                         WHERE Id = @Id
                         AND OwnerUserId = @OwnerUserId
                         """;

            await connection.ExecuteAsync(sql, new { Id = id, OwnerUserId = ownerUserId });
        }
    }
}
