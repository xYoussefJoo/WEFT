using Microsoft.EntityFrameworkCore;
using Weft.Domain.Common;

namespace Weft.Application.Catalog.Admin;

// The link (slug) is optional in the admin forms. A typed link is kept as is (a taken one is refused later);
// an empty one is built from the English name and gets -2, -3… when taken: two "Chronicle" products
// become "chronicle" and "chronicle-2" instead of failing.
internal static class FreeSlug
{
    public static async Task<string> PickAsync(IQueryable<string> otherSlugs, string? typed, string nameEn, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(typed)) return typed;

        var baseSlug = Slug.From(nameEn);
        var taken = (await otherSlugs.Where(s => s == baseSlug || s.StartsWith(baseSlug + "-")).ToListAsync(ct)).ToHashSet();
        if (!taken.Contains(baseSlug)) return baseSlug;

        for (var n = 2; ; n++)
        {
            var suffix = $"-{n}";
            var candidate = baseSlug[..Math.Min(baseSlug.Length, Slug.MaxLength - suffix.Length)].TrimEnd('-') + suffix;
            if (!taken.Contains(candidate)) return candidate;
        }
    }
}
