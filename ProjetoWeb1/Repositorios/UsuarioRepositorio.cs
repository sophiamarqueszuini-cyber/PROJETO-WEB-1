using MySql.Data.MySqlClient;
using ProjetoWeb1.Models;

namespace ProjetoWeb1.Repositorios
{
    public class UsuarioRepositorio(IConfiguration config)
    {
        private readonly string _connectionString = config.GetConnectionString("Conexao")
        public LoginViewModel Validar(string email, string senha)
        {
            using var conn = new MySqlConnection(_connectionString);
        }   
    
    }
}
