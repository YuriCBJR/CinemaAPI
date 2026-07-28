using CinemaAPI.Data;
using CinemaAPI.DTOs;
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
}
