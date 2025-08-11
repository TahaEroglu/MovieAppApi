using AutoMapper;
using Entities.Models;
using Entities.DTOs;

namespace Operations.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Movie → MovieDto ve tersine dönüşüm
            CreateMap<Movie, MovieDto>().ReverseMap();

            // Movie → MovieDetailDto dönüşüm
            CreateMap<Movie, MovieDetailDto>()
                .ForMember(dest => dest.Actors, opt => opt.MapFrom(src => src.MovieActors));

            // Actor → ActorDto ve tersine dönüşüm
            CreateMap<Actor, ActorDto>().ReverseMap();

            // MovieActor → MovieActorDto (id içerikli DTO) ve tersine dönüşüm
            CreateMap<MovieActor, MovieActorDto>().ReverseMap();

            // MovieActor → MovieActorDisplayDto (görsel amaçlı, ad ve karakter için)
            CreateMap<MovieActor, MovieActorDisplayDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Actor.Name))
                .ForMember(dest => dest.Character, opt => opt.MapFrom(src => src.Character));

        }
    }
}
