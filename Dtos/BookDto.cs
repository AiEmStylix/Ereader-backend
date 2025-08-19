namespace library.Dtos;

// For reading data
public record BookDto(int Id, string Title, string Author);

// For creating a new book
public record CreateBookDto(string Title, string Author);

// For updating an existing book
public record UpdateBookDto(string Title, string Author);