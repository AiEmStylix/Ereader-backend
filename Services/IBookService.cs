using library.Dtos;
using library.Models;

namespace library.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();

    Task<BookDto?> GetBookByIdAsync(int id);
    
    Task<BookDto?> AddBookAsync(CreateBookDto dto);
    
    Task<BookDto?> UpdateBookAsync(UpdateBookDto dto, int id);

    Task<bool> DeleteBookAsync(int id);
    Task<bool> RestoreBookAsync(int id);
}