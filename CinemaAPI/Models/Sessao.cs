namespace CinemaAPI.Models
{
    public class Sessao
    {
        public int Id { get; set; }
        public int FilmeId { get; set; }
        public Filme? Filme { get; set; }
        public int SalaId { get; set; }
        public Sala? Sala { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public decimal Preco { get; set; }
        public ICollection<SessaoCadeira> SessoesCadeiras { get; set; } = new List<SessaoCadeira>();
    }
}
