using AutoMapper;
using MuseumCatalogMini.Services.DTOs.Museums;
using MuseumCatalogMini.Web.Models.Museums;

namespace MuseumCatalogMini.Web.Mappings;

public class WebProfile : Profile
{
    public WebProfile()
    {
        CreateMap<MuseumCreateViewModel, MuseumCreateDto>()
            .ReverseMap();
    }
}