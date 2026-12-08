using Microsoft.EntityFrameworkCore;
using MuseumCatalogMini.Data;
using MuseumCatalogMini.Data.Entities;
using MuseumCatalogMini.Services.Contracts;
using MuseumCatalogMini.Services.DTOs.Museums;

namespace MuseumCatalogMini.Services;

public class MuseumService : IMuseumService
{
    private readonly MuseumDbContext _db;

    public MuseumService(MuseumDbContext db)
    {
        _db = db;
    }

    public Task<List<MuseumListDto>> GetAll()
    {
        return _db.Museums
            .OrderBy(m => m.Name)
            .Select(m => new MuseumListDto
            {
                MuseumId = m.MuseumId,
                Name = m.Name,
                Region = m.Region,
                Type = m.Type,
                EntryTax = m.EntryTax,
                ExhibitCount = m.Exhibits.Count,
                CuratorCount = m.Curators.Count,
                ExhibitionCount = m.Exhibitions.Count
            })
            .ToListAsync();
    }

    public async Task CreateAsync(MuseumCreateDto dto)
    {
        var museum = new Museum
        {
            MuseumId = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Region = dto.Region.Trim(),
            Type = dto.Type.Trim(),
            EntryTax = dto.EntryTax,
            Description = dto.Description ?? string.Empty
        };

        _db.Museums.Add(museum);
        await _db.SaveChangesAsync();
    }

    public Task<bool> NameExistsAsync(string name, string region)
    {
        return _db.Museums.AnyAsync(m => m.Name == name && m.Region == region);
    }
}