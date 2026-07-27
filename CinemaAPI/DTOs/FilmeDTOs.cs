namespace CinemaAPI.DTOs;

public record CriarFilmeDto(
    string Titulo,
    int DuracaoMinutos
    );

public record FilmeResponseDto(
    int Id,
    string Titulo,
    int DuracaoMinutos
    );