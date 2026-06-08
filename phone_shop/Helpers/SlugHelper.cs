using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace phone_shop.Helpers;

public static class SlugHelper
{
    public static string Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Guid.NewGuid().ToString("N");
        }

        var normalized = value.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        var slug = Regex.Replace(
            builder.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant(),
            @"[^a-z0-9]+",
            "-").Trim('-');

        return string.IsNullOrWhiteSpace(slug) ? Guid.NewGuid().ToString("N") : slug;
    }
}
