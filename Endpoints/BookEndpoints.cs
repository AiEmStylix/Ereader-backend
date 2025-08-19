using library.Dtos;
using library.Services;

namespace library.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/books").WithTags("Books").WithOpenApi(); //Add tags for swagger
        
        //Get all books
        group.MapGet("/", async (IBookService service) =>
        {
            var books = await service.GetAllBooksAsync();
            return Results.Ok(books);
        });
        
        //Get book by id
        group.MapGet("/{id:int}", async (int id, IBookService service) =>
        {
            var book = await service.GetBookByIdAsync(id);
            return book is not null ? Results.Ok(book) : Results.NotFound();
        });
        
        //Create new book
        group.MapPost("/", async (IBookService service, CreateBookDto dto) =>
        {
            try
            {
                var created = await service.AddBookAsync(dto);
                if (created is null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                return Results.Created($"/books/{created.Id}", created);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        });
        
        //Update book
        group.MapPut("/{id:int}", async (int id, IBookService service, UpdateBookDto dto) =>
        {
            try
            {
                var updated = await service.UpdateBookAsync(dto, id);
                return Results.Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        });
        
        //Delete bool
        group.MapDelete("/{id:int}", async (IBookService service, int id) =>
        {
            try
            {
                await service.DeleteBookAsync(id);
                //Return 204 if successfully
                return Results.NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        });
        
        //Restore book
        group.MapPost("/{id:int}/restore", async (IBookService service, int id) =>
        {
            try
            { 
                await service.RestoreBookAsync(id);
                return Results.NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        });
        return app;
    }
}