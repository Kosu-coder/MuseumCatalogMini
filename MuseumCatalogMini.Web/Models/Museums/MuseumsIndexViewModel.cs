using MuseumCatalogMini.Services.DTOs.Museums;

namespace MuseumCatalogMini.Web.Models.Museums;

public class MuseumsIndexViewModel
{
    public IReadOnlyList<MuseumListDto> Museums { get; set; } = new List<MuseumListDto>();
}
