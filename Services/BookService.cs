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
        return books.Select(b => b.ToDto()).ToList();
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

    public async Task<BookDto?> UpdateBookAsync(UpdateBookDto dto, int id)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(dto.Author))
            throw new ArgumentException("Author is required.");

        var existing = await _repository.GetById(id);
        if (existing is null)
            throw new KeyNotFoundException($"Book with id {id} is not found");
        
        existing.Title = dto.Title;
        existing.Author = dto.Author;

        var updated = await _repository.UpdateAsync(existing);
        return updated?.ToDto();
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var deleted = await _repository.GetByIdIncludeDeleted(id);
        if (deleted is null)
            throw new KeyNotFoundException($"Book with id {id} is not found");
        //Check if book is marked as deleted
        if (deleted.IsDeleted)
            throw new InvalidOperationException($"Book with id {id} is already deleted");

        var status = await _repository.DeleteAsync(id);
        return status;
    }

    public async Task<bool> RestoreBookAsync(int id)
    {
        var deleted = await _repository.GetByIdIncludeDeleted(id);
        if (deleted is null)
        {
            throw new KeyNotFoundException($"Book with id {id} is not found");
        }
        if (!deleted.IsDeleted)
            throw new InvalidOperationException($"Book with id {id} is not deleted yet");

        deleted.IsDeleted = false;
        await _repository.UpdateAsync(deleted);
        return true;
    }
}