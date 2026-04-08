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

        public async Task<IEnumerable<Environment2D>> SelectAsync()
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, Name, MaxHeight, MaxLength
                         FROM Environment2D
                         """;

            return await connection.QueryAsync<Environment2D>(sql);
        }

        public async Task<Environment2D?> SelectAsync(Guid id)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         SELECT Id, Name, MaxHeight, MaxLength
                         FROM Environment2D
                         WHERE Id = @Id
                         """;

            return await connection.QuerySingleOrDefaultAsync<Environment2D>(sql, new { Id = id });
        }

        public async Task InsertAsync(Environment2D environment)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         INSERT INTO Environment2D (Id, Name, MaxHeight, MaxLength)
                         VALUES (@Id, @Name, @MaxHeight, @MaxLength)
                         """;

            await connection.ExecuteAsync(sql, environment);
        }

        public async Task UpdateAsync(Environment2D environment)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         UPDATE Environment2D
                         SET Name = @Name,
                             MaxHeight = @MaxHeight,
                             MaxLength = @MaxLength
                         WHERE Id = @Id
                         """;

            await connection.ExecuteAsync(sql, environment);
        }

        public async Task DeleteAsync(Guid id)
        {
            using var connection = new SqlConnection(_sqlConnectionString);

            string sql = """
                         DELETE FROM Environment2D
                         WHERE Id = @Id
                         """;

            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}