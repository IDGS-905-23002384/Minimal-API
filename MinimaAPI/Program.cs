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


app.Run();
