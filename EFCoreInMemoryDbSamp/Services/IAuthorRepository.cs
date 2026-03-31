using EFCoreInMemoryDbSamp.Entities;

namespace EFCoreInMemoryDbSamp.Services;

public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAllAuthorsAsync();
    
    Task<Author?> GetAuthorByIdAsync(Guid id);
    
    Task AddAuthorAsync(Author author);
    
    Task DeleteAuthorAsync(Guid id);
}
