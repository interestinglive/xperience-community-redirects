namespace XperienceCommunity.Redirects;

internal static class RedirectSourceUrlNormalizer
{
    public static string Normalize(string? sourceUrl)
    {
        var value = sourceUrl?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (Uri.TryCreate(value, UriKind.Absolute, out var absoluteUri)
            && (absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps))
        {
            value = absoluteUri.AbsolutePath;
        }
        else
        {
            var suffixIndex = value.IndexOfAny(['?', '#']);
            if (suffixIndex >= 0)
            {
                value = value[..suffixIndex];
            }
        }

        if (value.StartsWith("~/", StringComparison.Ordinal))
        {
            value = value[1..];
        }

        if (!value.StartsWith('/'))
        {
            value = $"/{value}";
        }

        return value.ToLowerInvariant();
    }
}
