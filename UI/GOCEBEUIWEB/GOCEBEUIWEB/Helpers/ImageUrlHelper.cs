using Microsoft.AspNetCore.Mvc;

namespace GOCEBEUIWEB.Helpers;

/// <summary>
/// Normalizes and resolves image URLs so they work in img src (supports ~/, /, relative, and http).
/// </summary>
public static class ImageUrlHelper
{
    /// <summary>
    /// Normalize ImageUrl before saving: relative paths become root-relative (/assets/...).
    /// Call this in Create/Edit POST before sending to API.
    /// </summary>
    public static string NormalizeForSave(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return string.Empty;
        var s = imageUrl.Trim();
        // Leave full URLs as-is
        if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            s.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return s;
        // Ensure root-relative: /assets/img/...
        if (s.StartsWith("~/"))
            s = "/" + s[2..].TrimStart('/');
        else if (!s.StartsWith("/"))
            s = "/" + s.TrimStart('/');
        return s;
    }

    /// <summary>
    /// Resolve image URL for display in img src. Supports ~/, /, relative, and http.
    /// Use in views: src="@ImageUrlHelper.ImageSrc((IUrlHelper)Url, Model.ImageUrl, "~/assets/img/default.png")"
    /// </summary>
    public static string ImageSrc(this IUrlHelper urlHelper, string? imageUrl, string defaultPath = "~/assets/img/placeholder.png")
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return urlHelper.Content(defaultPath) ?? "";
        var s = imageUrl.Trim();
        if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            s.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return s;
        // Convert to ~/ form for Url.Content
        var path = s.StartsWith("~/") ? s : s.StartsWith("/") ? "~" + s : "~/" + s.TrimStart('/');
        return urlHelper.Content(path) ?? path;
    }
}
