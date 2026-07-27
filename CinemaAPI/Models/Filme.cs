
namespace CinemaAPI.Models
{
    public class Filme
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int DuracaoMinutos { get; set; }
        public ICollection<Sessao> Sessoes { get; set; } = new List<Sessao>();
    }
}
