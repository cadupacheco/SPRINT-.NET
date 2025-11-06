namespace API_NET.Models
{
    public class Patio
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Localizacao { get; set; } = string.Empty;
        public ICollection<Moto> Motos { get; set; } = new List<Moto>();
    }
}