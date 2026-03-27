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
    public async Task<IEnumerable<Usuario>> getUser()
    {
      using var connection = _connection.CreateConnection();

      var sql = "SELECT Id, Nome FROM usuario";

      return await connection.QueryAsync<Usuario>(sql);
    }

    public async Task<Usuario> getUserById(int id)
    {
      using var connection = _connection.CreateConnection();

      var sql = "SELECT Id, Nome FROM usuario WHERE Id = @Id";

      if (string.IsNullOrEmpty(sql))
      {
        throw new Exception("SQL is null");
      }

      var user = await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
      if (user == null)
      {
        throw new Exception("User not found");
      }

      return user;
    }

    public async Task<Usuario> createUser(Usuario usuario)
    {
      using var connection = _connection.CreateConnection();

      var sql = "INSERT INTO usuario (Nome, Email, Senha) VALUES (@Nome, @Email, @Senha)";

      var user = await connection.QueryFirstOrDefaultAsync<Usuario>(sql, usuario);
      if (user == null)
      {
        throw new Exception("User not created");
      }

      return user;
    }
    public async Task<Usuario> updateUser(Usuario usuario)
    {
      using var connection = _connection.CreateConnection();

      var sql = "UPDATE usuario SET Nome = @Nome, Email = @Email, Senha = @Senha WHERE Id = @Id";

      var user = await connection.QueryFirstOrDefaultAsync<Usuario>(sql, usuario);
      if (user == null)
      {
        throw new Exception("User not updated");
      }
      return user;
    }
    public async Task<Usuario> deleteUsuario(int id)
    {
      using var connection = _connection.CreateConnection();
      var sql = "DELETE FROM usuario WHERE Id = @Id";

      var user = await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
      if (user == null)
      {
        throw new Exception("User not deleted");
      }
      return user;
    }
  }
}
