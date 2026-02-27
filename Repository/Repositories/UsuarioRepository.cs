using Dapper;
using Model.Properties;
using Repository.Data;

namespace Repository.Repositories
{
    public class UsuarioRepository
    {
        private readonly DbConnectionFactory _connection;

        public UsuarioRepository(DbConnectionFactory connection)
        {
            _connection = connection;
        }
        public async Task<IEnumerable<Usuario>> getUsuarios()
        {
            using var connection = _connection.CreateConnection();

            var sql = "SELECT Id, Nome FROM usuario";

            return await connection.QueryAsync<Usuario>(sql);
        }
    }
}
