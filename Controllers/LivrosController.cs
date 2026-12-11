using Chapter.API.DTOs;
using Chapter.API.Models;
using Chapter.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.API.Controllers;

[ApiController]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly LivroService _service;

    public LivrosController(LivroService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Livro>>> Listar()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Livro>> Buscar(int id)
    {
        var livro = await _service.BuscarAsync(id);

        if (livro is null)
            return NotFound(new { mensagem = "Livro nao encontrado." });

        return Ok(livro);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Livro>> Criar(LivroDto dados)
    {
        var livro = await _service.CriarAsync(dados);

        return CreatedAtAction(
            nameof(Buscar),
            new { id = livro.Id },
            livro);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(int id, LivroDto dados)
    {
        if (!await _service.AtualizarAsync(id, dados))
            return NotFound(new { mensagem = "Livro nao encontrado." });

        return NoContent();
    }

    [Authorize(Policy = "ExcluirLivros")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        if (!await _service.ExcluirAsync(id))
            return NotFound(new { mensagem = "Livro nao encontrado." });

        return NoContent();
    }
}


