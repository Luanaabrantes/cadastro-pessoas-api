using CadastroPessoas.Domain.Entities;
using CadastroPessoas.Domain.Interfaces;
using CadastroPessoas.Application.Interfaces;

namespace CadastroPessoas.Application.Services
{
    public class PessoaService : IPessoaService
    {
        private readonly IPessoaRepository _repository;
        public PessoaService(IPessoaRepository repository)
        {
            _repository = repository;
        }
        public List<Pessoa> Listar()
        {
            return _repository.Listar();
        }
        public Pessoa? BuscarPorId(int id)
        {
            return _repository.BuscarPorId(id);
        }
        public int Cadastrar(Pessoa pessoa)
        {
            ValidarPessoa(pessoa);
            return _repository.Cadastrar(pessoa);
        }
        public bool Atualizar(Pessoa pessoa)
        {
            ValidarPessoa(pessoa);
            return _repository.Atualizar(pessoa);
        }
        public bool Excluir(int id)
        {
            return _repository.Excluir(id);
        }

        private void ValidarPessoa(Pessoa pessoa)
        {
            if (string.IsNullOrWhiteSpace(pessoa.Nome))
                throw new ArgumentException("Nome é obrigatório");
            if (pessoa.Nome.Length > 255)
                throw new ArgumentException("Nome não pode ter mais de 255 caracteres");
            if (pessoa.Telefone != null && pessoa.Telefone.Length > 14)
                throw new ArgumentException("Telefone não pode ter mais de 14 caracteres");
        }


    }
}
