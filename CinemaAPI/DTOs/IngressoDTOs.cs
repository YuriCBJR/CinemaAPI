namespace CinemaAPI.DTOs;

public record CriarUsuarioDto(
        string Nome,
        string Email
    );

public record UsuarioResponseDto(
    Guid Id,
    string Nome,
    string Email
);

public record BloquearAssentosDto(
    Guid UsuarioId,
    List<int> SessoesCadeirasIds
);

public record BloqueioResponseDto(
    bool Sucesso,
    string Mensagem,
    DateTime Expiracao
);

public record RealizarCheckoutDto(
    Guid UsuarioId,
    List<int> SessoesCadeirasIds
);

public record IngressoResponseDto(
    int Id,
    string TituloFilme,
    string NomeSala,
    string Assento,
    DateTime DataCompra,
    decimal ValorPago,
    DateTime HorarioSessao
    
);
