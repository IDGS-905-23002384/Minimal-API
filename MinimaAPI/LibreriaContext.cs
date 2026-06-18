using Microsoft.EntityFrameworkCore;
using MinimaAPI.Models; 

namespace MinimaAPI
{
    public class LibreriaContext : DbContext
    {
        public LibreriaContext(DbContextOptions<LibreriaContext> options) : base(options)
        {
        }

        public DbSet<Editorial> Editoriales { get; set; } = null!;
        public DbSet<Autor> Autores { get; set; } = null!;
        public DbSet<Libro> Libros { get; set; } = null!;
        public DbSet<LibroAutor> LibroAutores { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Editorial>(editorial =>
            {
                editorial.ToTable("Editorial");
                editorial.HasKey(e => e.EditorialId);
                editorial.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<Autor>(autor =>
            {
                autor.ToTable("Autor");
                autor.HasKey(a => a.AutorId);
                autor.Property(a => a.Nombre).IsRequired().HasMaxLength(150);
                autor.Property(a => a.Pais).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Libro>(libro =>
            {
                libro.ToTable("Libro");
                libro.HasKey(l => l.LibroId);
                libro.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
                libro.Property(l => l.Precio).HasColumnType("decimal(18,2)");

                libro.HasOne(l => l.Editorial)
                     .WithMany(e => e.Libros)
                     .HasForeignKey(l => l.EditorialId);
            });

            modelBuilder.Entity<LibroAutor>(libroAutor =>
            {
                libroAutor.ToTable("LibroAutor");

                libroAutor.HasKey(la => new { la.LibroId, la.AutorId });

                libroAutor.HasOne(la => la.Libro)
                    .WithMany(l => l.LibroAutores)
                    .HasForeignKey(la => la.LibroId);

                libroAutor.HasOne(la => la.Autor)
                    .WithMany(a => a.LibroAutores)
                    .HasForeignKey(la => la.AutorId);
            });

            // Datos semilla
            List<Editorial> editorialesInit = new List<Editorial>
            {
                new Editorial { EditorialId = 1, Nombre = "Dialética" },
                new Editorial { EditorialId = 2, Nombre = "Penguin" },
                new Editorial { EditorialId = 3, Nombre = "Grupo Planeta" },
                new Editorial { EditorialId = 4, Nombre = "Almadia" }
            };

            modelBuilder.Entity<Editorial>().HasData(editorialesInit);
        }
    }
}