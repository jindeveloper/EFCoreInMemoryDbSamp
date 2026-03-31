using EFCoreInMemoryDbSamp.Context;
using EFCoreInMemoryDbSamp.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreInMemoryDbSamp.Services;

public class AuthorRepository : IAuthorRepository
{
    private MyDbContext _context;

    public AuthorRepository(MyDbContext context)
    {
        this._context = context;
    }

    public async Task AddAuthorAsync(Author author)
    {
        await this._context.Authors.AddAsync(author);
        await this._context.SaveChangesAsync();
    }

    public async Task DeleteAuthorAsync(Guid id)
    {
        var author = await this._context.Authors.SingleOrDefaultAsync(a => a.Id == id);

        if (author != null)
        {
            this._context.Authors.Remove(author);
            await this._context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
    {
        return await this._context.Authors.Include(item => item.Books).ToListAsync();
    }

    public async Task<Author?> GetAuthorByIdAsync(Guid id)
    {
        Author author = new Author();

        var result = await this._context.Authors.Include(item => item.Books).SingleOrDefaultAsync(a => a.Id == id);

        if (result != null)
        {
            author = result;
        }

        return author;

    }


}
