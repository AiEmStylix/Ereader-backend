using library.Models;

namespace library.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<BookModel>> GetAllAsync();
    Task<BookModel?> GetById(int id);
    Task<BookModel?> GetByIdIncludeDeleted(int id);
    Task<BookModel> AddAsync(BookModel model);
    Task<BookModel?> FindByTitleAsync(string title);
    Task<BookModel> UpdateAsync(BookModel model);
    Task<bool> DeleteAsync(int id);
}