namespace CinemaAPI.Models
{
    public class Sala
    {
        public int Id { get; set; }
        public int NumeroSala { get; set; }
        public int CapacidadeTotal { get; set; }
        public ICollection<Cadeira> Cadeiras { get; set; } = new List<Cadeira>();
        public ICollection<Sessao> Sessoes { get; set; } = new List<Sessao>();
    }
}
