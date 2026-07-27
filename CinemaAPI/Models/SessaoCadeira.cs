
namespace CinemaAPI.Models
{
    public class SessaoCadeira
    {
        public int Id { get; set; }
        public int SessaoId { get; set; }
        public Sessao? Sessao { get; set; }
        public int CadeiraId { get; set; }
        public Cadeira? Cadeira { get; set; }
        public StatusCadeira Status { get; set; } = StatusCadeira.Disponivel;
        public DateTime? BloqueadaAte { get; set; }
    }
    public enum StatusCadeira
    {
        Disponivel = 1,
        BloqueadaTemporariamente = 2, // Usuario no Checkout
        Ocupado = 3 // Compra confirmada
    }
}
