using CadastroPessoas.Domain.Entities;

namespace CadastroPessoas.Domain.Interfaces
{
    public interface IPessoaRepository
    {
        int Cadastrar(Pessoa pessoa);
        List<Pessoa> Listar();
        Pessoa? BuscarPorId (int id);
        bool Atualizar (Pessoa pessoa);
        bool Excluir (int id);
    }
}
