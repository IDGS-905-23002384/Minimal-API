using System.Threading;
using MinimaAPI;
using MinimaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSqlServer<LibreriaContext>(builder.Configuration.GetConnectionString("cnLibros"));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// CRUD AUTOR

    // Agregar un nuevo autor en la tabla de autores
app.MapPost("/api/autores", async ([FromServices] LibreriaContext dbContext, [FromBody] Autor autor
    ) =>
{
    //Agregamos la nueva taraea al dbcontext
    await dbContext.AddAsync(autor);
    //Guardamos cambios en la BD
    await dbContext.SaveChangesAsync();

    return Results.Ok($"El autor {autor.Nombre}, se registró exitosamente");
});

    // Consultar los autores en tabla de autores
app.MapGet("/api/autores", async ([FromServices] LibreriaContext dbContext) =>
{
    return Results.Ok(dbContext.Autores);
});

    // Modificar un autor
app.MapPut("/api/autores/{id}", async ([FromServices] LibreriaContext dbContext, [FromBody] Autor autor, [FromRoute] int id) =>
{
    var autorActual = await dbContext.Autores.FindAsync(id);
    if (autorActual != null)
    {
        //Modificamos los datos de la tarea
        autorActual.Nombre = autor.Nombre;
        autorActual.Pais = autor.Pais;
        //Guardamos cambios en la BD
        await dbContext.SaveChangesAsync();
        return Results.Ok($"El autor {autorActual.Nombre}, se modificó exitosamente");
    }
    return Results.NotFound();
});

    // Eliminar un autor
app.MapDelete("/api/autores/{id}", async ([FromServices] LibreriaContext dbContext, [FromRoute] int id) =>
{
    var autorActual = await dbContext.Autores.FindAsync(id);
    if (autorActual != null)
    {
        //Eliminar la tarea del context
        dbContext.Remove(autorActual);

        //Guardamos cambios en la BD
        await dbContext.SaveChangesAsync();
        return Results.Ok($"El autor {autorActual.Nombre}, se eliminó exitosamente");
    }
    return Results.NotFound();

});

// LIBRO 

// Agregar un nuevo libro en la tabla de libros con todos los datos incluidos id's de autores
app.MapPost("/api/libros", async ([FromServices] LibreriaContext dbContext, [FromBody] CrearLibro crear
    ) =>
{
    var nuevoLibro = new Libro
    {
        Titulo = crear.Titulo,
        NumPaginas = crear.NumPaginas,
        FechaPublicacion = crear.FechaPublicacion,
        Edicion = crear.Edicion,
        Precio = crear.Precio,
        EditorialId = crear.EditorialId,
    };

    foreach (var autorId in crear.AutorIds)
    {
        nuevoLibro.LibroAutores.Add(new LibroAutor
        {
            AutorId = autorId
        });
    }

    //Agregamos la nueva taraea al dbcontext
    await dbContext.AddAsync(nuevoLibro);
    //Guardamos cambios en la BD
    await dbContext.SaveChangesAsync();

    return Results.Ok($"El autor {nuevoLibro.Titulo}, se registró exitosamente");
});

    // GET
app.MapGet("/api/libros", async ([FromServices] LibreriaContext dbContext) =>
{
    return Results.Ok(await dbContext.Libros.Include(p => p.Editorial).ToListAsync());
});

    // PUT
app.MapPut("/api/libros/{id}", async ([FromServices] LibreriaContext dbContext, [FromBody] Libro libro, [FromRoute] int id) =>
{
    var libroActual = await dbContext.Libros.FindAsync(id);

    if (libroActual != null)
    {
        libroActual.Titulo = libro.Titulo;
        libroActual.NumPaginas = libro.NumPaginas;
        libroActual.FechaPublicacion = libro.FechaPublicacion;
        libroActual.Edicion = libro.Edicion;
        libroActual.Precio = libro.Precio;
        libroActual.EditorialId = libro.EditorialId;

        await dbContext.SaveChangesAsync();

        return Results.Ok($"El libro '{libroActual.Titulo}' se modificó exitosamente.");
    }

    return Results.NotFound("No se encontró el libro especificado.");
});

    // ELIMINAR UN LIBRO EN ESPECÍFICO
app.MapDelete("/api/libros/{id}", async ([FromServices] LibreriaContext dbContext, [FromRoute] int id) =>
{
    var libroActual = await dbContext.Libros.FindAsync(id);

    if (libroActual != null)
    {
        // Removemos el libro del contexto
        dbContext.Remove(libroActual);

        await dbContext.SaveChangesAsync();

        return Results.Ok($"El libro '{libroActual.Titulo}' se eliminó exitosamente.");
    }

    return Results.NotFound("No se encontró el libro que deseas eliminar.");
});

app.Run();
