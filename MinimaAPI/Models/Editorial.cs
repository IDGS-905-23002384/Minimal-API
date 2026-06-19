using System.Text.Json.Serialization;

namespace MinimaAPI.Models
{
    public class Editorial
    {
        public int EditorialId { get; set; }
        public string? Nombre { get; set; }

        [JsonIgnore]
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
