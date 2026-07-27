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
}
