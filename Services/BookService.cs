using library.Dtos;
using library.Extensions;
using library.Repositories;

namespace library.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _repository.GetAllAsync();
        return books.Select(b => b.ToDto());
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _repository.GetById(id);
        if (book is null)
        {
            return null;
        }
        return book.ToDto();
    }

    public async Task<BookDto?> AddBookAsync(CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(dto.Author))
            throw new ArgumentException("Author is required.");

        var existing = await _repository.FindByTitleAsync(dto.Title);
        if (existing is not null)
            throw new InvalidOperationException("A book with this title already exists.");

        var created = await _repository.AddAsync(dto.ToModel());
        return created?.ToDto();
    }

    public async Task<BookDto?> UpdateBookAsync(UpdateBookDto dto)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> RestoreBookAsync(int id)
    {
        throw new NotImplementedException();
    }
}