using CinemaAPI.Data;
using CinemaAPI.DTOs;
using CinemaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAPI.Controllers;

[ApiController]
[Route("[Controller]")]
public class FilmeController : ControllerBase
{
    private readonly CinemaContext _context;
    public FilmeController(CinemaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FilmeResponseDto>>> GetFilmes()
    {
        var filmes = await _context.Filmes
            .Select(f => new FilmeResponseDto(f.Id, f.Titulo, f.DuracaoMinutos))
            .ToListAsync();

        return Ok(filmes);
    }

    [HttpPost]
    public async Task<IActionResult> PostFilme([FromBody] CriarFilmeDto dto)
    {
        try
        {
            var filmeExiste = _context.Filmes.FirstOrDefault(f => f.Titulo == dto.Titulo);
            if (filmeExiste == null)
            {
                _context.Add(dto);
                _context.SaveChanges();
                return Ok("Filme adicionado com sucesso!");
            }
            else
            {
                return BadRequest("Filme ja cadastrado");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFilme(int id)
    {
        var filme = await _context.Filmes.Include(f => f.Sessoes).FirstOrDefaultAsync(f => f.Id == id);
        if (filme == null)
            return NotFound("Filme não encontrado");

        if (filme.Sessoes.Any())
        return BadRequest("Impossivel excluir pois existem sessões atreladas a este filme.");

        _context.Filmes.Remove(filme);
        await _context.SaveChangesAsync();
        return Ok("Filme removido com sucesso");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutFilme(int id, [FromBody] CriarFilmeDto dto)
    {
        var filme = await _context.Filmes.FirstOrDefaultAsync(f => f.Id == id);
        if (filme == null)
            return NotFound("Filme não encontrado");

        filme.Titulo = dto.Titulo;
        filme.DuracaoMinutos = dto.DuracaoMinutos;
        await _context.SaveChangesAsync();
        return Ok("Filme atualizado com sucesso!");
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchFilme(int id, CriarFilmeDto dto)
    {
        var filme = await _context.Filmes.FirstOrDefaultAsync(f => f.Id == id);
        if (filme == null)
            return NotFound("Filme não encontrado");
        if (!string.IsNullOrEmpty(dto.Titulo))
        {
            filme.Titulo = dto.Titulo;
        }
        if (dto.DuracaoMinutos > 0)
        {
            filme.DuracaoMinutos = dto.DuracaoMinutos;
        }
        await _context.SaveChangesAsync();
        return Ok("Atualizado com sucesso!"); 
    }

}
