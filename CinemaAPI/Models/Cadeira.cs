
using System.Globalization;

namespace CinemaAPI.Models
{
    public class Cadeira
    {
        public int Id { get; set; }
        public int SalaId { get; set; }
        public Sala? Sala { get; set; }
        public int Numero { get; set; }
        public string Fila { get; set; } = string.Empty;

    }
}
