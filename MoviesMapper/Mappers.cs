using APIs_Movies_JMHV.DAL.Dtos.Category;
using APIs_Movies_JMHV.DAL.Dtos.Movie;
using APIs_Movies_JMHV.DAL.Models;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace APIs_Movies_JMHV.MoviesMapper
{
    public class Mappers : Profile
    {
        public Mappers()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, CategoryCreateUpdateDto>().ReverseMap();
            CreateMap<Movie, MovieDto>().ReverseMap();
            CreateMap<MovieCreateUpdateDto, Movie>();
        }
    }
}
