namespace API_NET.Models
{
    public class Modelo
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public ICollection<Moto> Motos { get; set; } = new List<Moto>();
    }
}