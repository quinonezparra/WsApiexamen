using Microsoft.EntityFrameworkCore;
using WsApiexamen.DB;
using WsApiexamen.Entidad;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/AgregarExamen", async (
    TblExamen examen,
    AppDbContext db) =>
{
    using var transaction =
        await db.Database.BeginTransactionAsync();

    try
    {
        db.TblExamen.Add(examen);

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return Results.Ok(new
        {
            CodigoRetorno = 0,
            DescripcionRetorno =
                "Registro insertado satisfactoriamente"
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();

        return Results.BadRequest(new
        {
            CodigoRetorno = -1,
            DescripcionRetorno = ex.Message
        });
    }
});

app.MapPut("/ActualizarExamen", async (
    TblExamen datos,
    AppDbContext db) =>
{
    using var transaction =
        await db.Database.BeginTransactionAsync();

    try
    {
        var examen =
            await db.TblExamen.FindAsync(datos.Id);

        if (examen == null)
        {
            return Results.NotFound(new
            {
                CodigoRetorno = false,
                DescripcionRetorno =
                    "Registro no encontrado"
            });
        }

        examen.Nombre = datos.Nombre;
        examen.Descripcion = datos.Descripcion;

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return Results.Ok(new
        {
            CodigoRetorno = true,
            DescripcionRetorno =
                "Registro actualizado satisfactoriamente"
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();

        return Results.BadRequest(new
        {
            CodigoRetorno = -1,
            DescripcionRetorno = ex.Message
        });
    }
});

app.MapDelete("/EliminarExamen/{id}", async (
    int id,
    AppDbContext db) =>
{
    using var transaction =
        await db.Database.BeginTransactionAsync();

    try
    {
        var examen =
            await db.TblExamen.FindAsync(id);

        if (examen == null)
        {
            return Results.NotFound(new
            {
                CodigoRetorno = false,
                DescripcionRetorno =
                    "Registro no encontrado"
            });
        }

        db.TblExamen.Remove(examen);

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return Results.Ok(new
        {
            CodigoRetorno = true,
            DescripcionRetorno =
                "Registro eliminado satisfactoriamente"
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();

        return Results.BadRequest(new
        {
            CodigoRetorno = -1,
            DescripcionRetorno = ex.Message
        });
    }
});

app.MapGet("/ConsultarExamen", async (
    int? Id,
    string? Nombre,
    string? Descripcion,
    AppDbContext db) =>
{
    var query = db.TblExamen.AsQueryable();

    // Si NO envían parámetros -> regresar TODOS
    if (!Id.HasValue &&
        string.IsNullOrWhiteSpace(Nombre) &&
        string.IsNullOrWhiteSpace(Descripcion))
    {
        var todos = await query.ToListAsync();

        return Results.Ok(todos);
    }

    // Si vienen los 3 parámetros -> búsqueda EXACTA
    if (Id.HasValue &&
        !string.IsNullOrWhiteSpace(Nombre) &&
        !string.IsNullOrWhiteSpace(Descripcion))
    {
        query = query.Where(x =>
            x.Id == Id.Value &&
            x.Nombre == Nombre &&
            x.Descripcion == Descripcion);
    }
    else
    {
        // Id -> EXACTO
        if (Id.HasValue)
        {
            query = query.Where(x =>
                x.Id == Id.Value);
        }

        // Nombre -> LIKE
        if (!string.IsNullOrWhiteSpace(Nombre))
        {
            query = query.Where(x =>
                x.Nombre!.Contains(Nombre));
        }

        // Descripcion -> LIKE
        if (!string.IsNullOrWhiteSpace(Descripcion))
        {
            query = query.Where(x =>
                x.Descripcion!.Contains(Descripcion));
        }
    }

    var resultado = await query.ToListAsync();

    return Results.Ok(resultado);
});

app.Run();
