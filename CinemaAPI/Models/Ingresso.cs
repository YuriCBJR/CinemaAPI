namespace CinemaAPI.Models
{
    public class Ingresso
    {
        public int Id { get; set; }

        // 1. Quem comprou o ingresso
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // 2. Vinculo direto com o assento RESERVADO/OCUPADO nesta sessão
        public int SessaoCadeiraId { get; set; }
        public SessaoCadeira? SessaoCadeira { get; set; }

        // 3. Informacoes financeiras e de validacao
        public decimal ValorPago { get; set; }
        public DateTime DataCompra { get; set; } = DateTime.UtcNow;
    }
}