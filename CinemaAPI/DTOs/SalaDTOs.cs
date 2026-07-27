using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CinemaAPI.DTOs;

public record CriarSalaDto(
   int NumeroSala,
   int CapacidadeTotal
   );

public record SalaResponseDto(
    int Id,
    int NumeroSala,
    int CapacidadeTotal
    );

public record CadeiraResponseDto(
   int Id,
   int Numero,
   string Fila
   );
