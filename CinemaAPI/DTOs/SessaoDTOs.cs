namespace CinemaAPI.DTOs;

public record CriarSessaoDto(
        int FilmeId,
        int SalaId,
        DateTime DataHoraInicio,
        decimal Preco
    );

public record SessaoResponseDto(
    int Id,
    string TituloFilme,
    string NomeSala,
    DateTime DataHoraInicio,
    decimal Preco);

public record MapaAssentosResponseDto(
    int SessaoId,
    string TituloFilme,
    List<AssentoSessaoDto> Assentos
    );

public record AssentoSessaoDto(
    int SessaoCadeiraId,
    int CadeiraId,
    string Fila,
    int Numero,
    string Status
    );