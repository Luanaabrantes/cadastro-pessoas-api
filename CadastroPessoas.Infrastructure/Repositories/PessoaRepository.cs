using Microsoft.Data.SqlClient;
using Dapper;
using CadastroPessoas.Domain.Entities;
using CadastroPessoas.Domain.Interfaces; 

namespace CadastroPessoas.Infrastructure.Repositories
{

    public class PessoaRepository : IPessoaRepository
    {
        private readonly string _connectionString;
        public PessoaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Pessoa> Listar()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "SELECT * FROM Pessoas";
            List<Pessoa> pessoas = connection.Query<Pessoa>(sql).ToList();
            return pessoas;
        }

        public Pessoa? BuscarPorId(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "SELECT * FROM Pessoas WHERE Id = @Id";
            Pessoa? pessoa = connection.QueryFirstOrDefault<Pessoa>(sql, new { Id = id });
            return pessoa;
        }

        public int Cadastrar(Pessoa pessoa)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "INSERT INTO Pessoas (Nome, Telefone) VALUES (@Nome, @Telefone); SELECT CAST(SCOPE_IDENTITY() as int)";
            int id = connection.QuerySingle<int>(sql, new { Nome = pessoa.Nome, Telefone = pessoa.Telefone });
            return id;
        }

        public bool Atualizar(Pessoa pessoa)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "UPDATE Pessoas SET Nome = @Nome, Telefone = @Telefone WHERE Id = @Id";
            int linhasAfetadas = connection.Execute(sql, new { Nome = pessoa.Nome, Telefone = pessoa.Telefone, Id = pessoa.Id });
            return  linhasAfetadas > 0;
        }

        public bool Excluir(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "DELETE FROM Pessoas WHERE Id = @Id";
            int linhasAfetadas = connection.Execute(sql, new { Id = id });
            return linhasAfetadas > 0;
        }
    }
}
