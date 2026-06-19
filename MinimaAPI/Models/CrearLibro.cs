namespace MinimaAPI.Models
{
    public class CrearLibro
    {
        public string? Titulo { get; set; }
        public int NumPaginas { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public int Edicion { get; set; }
        public decimal Precio { get; set; }
        public int EditorialId { get; set; }
        public List<int> AutorIds { get; set; } = new List<int>();
    }
}