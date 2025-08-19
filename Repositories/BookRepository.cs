using library.Database;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookModel>> GetAllAsync()
    {
        return await _context.Books.Where(b => !b.IsDeleted).ToListAsync();
    }

    public async Task<BookModel?> GetById(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id & !b.IsDeleted);
        if (book == null)
            throw new KeyNotFoundException($"Book with id {id} not found");
        return book;
    }

    public async Task<BookModel?> GetByIdIncludeDeleted(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task<BookModel> AddAsync(BookModel model)
    {
        await _context.Books.AddAsync(model);
        await _context.SaveChangesAsync();
        return model;
    }

    public async Task<BookModel?> FindByTitleAsync(string title)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Title == title && !b.IsDeleted);
    }

    public async Task<BookModel> UpdateAsync(BookModel model)
    {
        _context.Books.Update(model);
        await _context.SaveChangesAsync();
        return model;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null || book.IsDeleted)
        {
            return false;
        }
        else
        {
            book.IsDeleted = true;
            book.DeletedAt = DateTime.UtcNow;
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}