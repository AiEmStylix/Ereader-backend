using System.ComponentModel.DataAnnotations;

namespace library.Models;

public class BookModel
{
    public int Id { get; set; }
    [MaxLength(255)]
    public string Title { get; set; } = String.Empty;
    [MaxLength(255)]
    public string Author { get; set; } = String.Empty;

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}