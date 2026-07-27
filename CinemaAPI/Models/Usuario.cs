namespace CinemaAPI.Models
{
    public class Usuario
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public ICollection<Ingresso> Ingressos { get; set; } = new List<Ingresso>();
    }
}
