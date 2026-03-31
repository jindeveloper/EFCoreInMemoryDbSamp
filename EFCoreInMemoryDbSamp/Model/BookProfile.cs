using AutoMapper;

namespace EFCoreInMemoryDbSamp.Model
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<Entities.Book, Model.Book>();
        }
    }
}
