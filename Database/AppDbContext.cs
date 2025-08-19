using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<BookModel> Books { get; set; }
}