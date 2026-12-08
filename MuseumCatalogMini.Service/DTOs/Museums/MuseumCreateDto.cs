using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuseumCatalogMini.Services.DTOs.Museums;

public class MuseumCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal EntryTax { get; set; }
    public string? Description { get; set; }
}
