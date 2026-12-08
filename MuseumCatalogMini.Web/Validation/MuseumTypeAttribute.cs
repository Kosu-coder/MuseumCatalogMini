using System.ComponentModel.DataAnnotations;

namespace MuseumCatalogMini.Web.Validation;

public class MuseumTypeAttribute : ValidationAttribute
{
    private static readonly string[] AllowedTypes =
    {
        "Исторически",
        "Художествен",
        "Археологически",
        "Етнографски",
        "Природонаучен",
        "Технически"
    };

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is string type && AllowedTypes.Contains(type.Trim()))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            $"Полето {validationContext.DisplayName} трябва да е едно от: {string.Join(", ", AllowedTypes)}.");
    }
}