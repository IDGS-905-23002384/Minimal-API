namespace MinimaAPI.Models
{
    public class Libro
    {
        public int LibroId { get; set; }
        public string? Titulo { get; set; }
        public int NumPaginas { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public int Edicion {  get; set; }
        public decimal Precio { get; set; }
        public int EditorialId { get; set; }
        public Editorial? Editorial { get; set; }

        public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
    }
}
