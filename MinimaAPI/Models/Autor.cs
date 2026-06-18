namespace MinimaAPI.Models
{
    public class Autor
    {
        public int AutorId { get; set; }
        public string? Nombre { get; set; }

        public string? Pais {  get; set; }

        public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
    }
}
