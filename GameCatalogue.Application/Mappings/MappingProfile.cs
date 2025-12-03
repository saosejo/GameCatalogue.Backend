using AutoMapper;
using GameCatalogue.Application.Models;
using GameCatalogue.Domain.Entities;

namespace GameCatalogue.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<VideoGame, VideoGameViewModel>().ReverseMap();
            CreateMap<UpdateVideoGameViewModel, VideoGame>();
        }
    }
}
