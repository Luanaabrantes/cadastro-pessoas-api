using CadastroPessoas.Domain.Entities;

namespace CadastroPessoas.Application.Interfaces
{
    public interface IPessoaService
    {
        List<Pessoa> Listar();
        Pessoa? BuscarPorId(int id);
        int Cadastrar(Pessoa pessoa);
        bool Atualizar(Pessoa pessoa);
        bool Excluir(int id);


    }
}
