namespace EFCoreInMemoryDbSamp.Entities;

public class Book
{
    public Book(string title)
    {
        this.Title  = title;
    }
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid AuthorId { get; set; }

    public Author? Author { get; set; }
}
