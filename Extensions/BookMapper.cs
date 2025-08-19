using library.Dtos;
using library.Models;

namespace library.Extensions;

public static class BookMapper
{
    public static BookDto ToDto(this BookModel model)
    {
        return new BookDto(model.Id, model.Title, model.Author);
    }

    public static BookModel ToModel(this CreateBookDto dto)
    {
        return new BookModel
        {
            Title = dto.Title,
            Author = dto.Author,
            IsDeleted = false
        };
    }

    public static void UpdateModel(this BookModel model, UpdateBookDto dto)
    {
        model.Title = dto.Title;
        model.Author = dto.Author;
        // keep IsDeleted as-is
    }
}