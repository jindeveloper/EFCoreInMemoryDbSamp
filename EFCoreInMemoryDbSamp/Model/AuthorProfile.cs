using AutoMapper;

namespace EFCoreInMemoryDbSamp.Model;

public class AuthorProfile : Profile
{
    public AuthorProfile()
    {
        CreateMap<Entities.Author, Author>();
    }
}
