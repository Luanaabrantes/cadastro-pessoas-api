using Microsoft.AspNetCore.Mvc;
using CadastroPessoas.Application.Interfaces;
using CadastroPessoas.Domain.Entities;

namespace CadastroPessoas.API.Controllers
{
    [ApiController]
    [Route("api/pessoas")]
    public class PessoaController : ControllerBase
    {
        private readonly IPessoaService _service;
        public PessoaController(IPessoaService service)
        {
            _service = service;
        }
        [HttpGet]
        public ActionResult<List<Pessoa>> Listar()
        {
            var pessoas = _service.Listar();
            return Ok(pessoas);
        }
        [HttpGet("{id}")]
        public ActionResult<Pessoa> BuscarPorId(int id)
        {
            var pessoa = _service.BuscarPorId(id);
            if (pessoa == null)
                return NotFound();
            return Ok(pessoa);
        }
        [HttpPost]
        public ActionResult<int> Cadastrar(Pessoa pessoa)
        {
            try
            {
                var id = _service.Cadastrar(pessoa);
                return CreatedAtAction(nameof(BuscarPorId), new { id }, id);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public ActionResult Atualizar(int id, Pessoa pessoa)
        {
            if (id != pessoa.Id)
                return BadRequest("ID da pessoa não corresponde ao ID da URL");
            try
            {
                var atualizado = _service.Atualizar(pessoa);
                if (!atualizado)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public ActionResult Excluir(int id)
        {
            var excluido = _service.Excluir(id);
            if (!excluido)
                return NotFound();
            return NoContent();
        }
    }
}
