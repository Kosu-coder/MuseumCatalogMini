using System.ComponentModel.DataAnnotations;
using MuseumCatalogMini.Web.Validation;

namespace MuseumCatalogMini.Web.Models.Museums;

public class MuseumCreateViewModel
{
    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Полето {0} трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [StringLength(100, ErrorMessage = "Полето {0} може да е най-много {1} символа.")]
    [Display(Name = "Област")]
    public string Region { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [MuseumType]
    [Display(Name = "Тип")]
    public string Type { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
    [Display(Name = "Цена на входа (лв.)")]
    public decimal EntryTax { get; set; }

    [StringLength(1000, ErrorMessage = "Полето {0} може да е най-много {1} символа.")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }
}