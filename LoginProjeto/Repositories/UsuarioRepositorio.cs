using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using LoginProjeto.Controllers;
using LoginProjeto.Models;

namespace LoginProjeto.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<UsuarioModel> _password;
        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            _password = new PasswordHasher<UsuarioModel>();
        }
    public async Task<bool> Cadastrar(UsuarioModel usuario, string senhaPura)
        {
            try
            {
                usuario.Senha = _password.HashPassword(usuario, senhaPura);
                using var conexao = new MySqlConnection(_connectionString);
                await conexao.OpenAsync();

                var query = "insert into usuarios (Nome, Email, Senha) values (@Nome, @Email, @Senha)";
                using var comando = new MySqlCommand(query, conexao);

                comando.Parameters.AddWithValue("@Nome", usuario.Nome);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@Senha", usuario.Senha);

                var linhasAfetadas = await comando.ExecuteNonQueryAsync();

                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                throw new Exception($"Erro detalhado no MySQL: {ex.Message}");
            }
        }

        public async Task<UsuarioModel> BuscarEmail(string email)
        {
            using var conexao = new MySqlConnection(_connectionString);
            await conexao.OpenAsync();

            var query = "select Id, Nome, Email, Senha from usuarios where Email = @Email";
            using var comando = new MySqlCommand(query, conexao);
            comando.Parameters.AddWithValue("@Email", email);

            using var reader = await comando.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            {

                return new UsuarioModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString(),
                    Email = reader["Email"].ToString(),
                    Senha = reader["Senha"].ToString(),
                };
            }
            return null;
        }
    }
}
