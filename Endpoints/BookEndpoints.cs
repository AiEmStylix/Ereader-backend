using library.Dtos;
using library.Services;

namespace library.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/books").WithTags("Books").WithOpenApi(); //Add tags for swagger
        
        group.MapGet("/", async (IBookService service) =>
        {
            var books = await service.GetAllBooksAsync();
            return Results.Ok(books);
        });

        group.MapGet("/{id:int}", async (int id, IBookService service) =>
        {
            var book = await service.GetBookByIdAsync(id);
            return book is not null ? Results.Ok(book) : Results.NotFound();
        });

        // group.MapPost("/", async (IBookService service, CreateBookDto dto) =>
        // {
        //     var created = await service.AddBookAsync(dto);
        //     return created is not null ? Results.Created(created)
        // })

        return app;
    }
}