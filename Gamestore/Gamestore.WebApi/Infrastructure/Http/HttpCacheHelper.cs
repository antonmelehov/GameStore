using Microsoft.Net.Http.Headers;

namespace Gamestore.WebApi.Infrastructure.Http;

public static class HttpCacheHelper
{
    public static bool TryHandleConditionalGet(
        HttpRequest request,
        HttpResponse response,
        string? etag,
        DateTimeOffset? lastModified,
        TimeSpan maxAge)
    {
        response.Headers[HeaderNames.CacheControl] = $"public,max-age={(int)maxAge.TotalSeconds}";

        var normalizedEtag = NormalizeEtag(etag);
        if (normalizedEtag is not null)
        {
            response.Headers[HeaderNames.ETag] = normalizedEtag;

            if (request.Headers.TryGetValue(HeaderNames.IfNoneMatch, out var inm) && inm.Count > 0)
            {
                foreach (var candidate in inm.SelectMany(v => v.Split(',')).Select(v => v.Trim()))
                {
                    if (candidate == "*" || string.Equals(candidate, normalizedEtag, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
            }
        }

        if (lastModified is not null)
        {
            var lm = lastModified.Value;
            response.Headers[HeaderNames.LastModified] = lm.ToString("R");

            if (request.Headers.TryGetValue(HeaderNames.IfModifiedSince, out var ims) && ims.Count > 0)
            {
                if (DateTimeOffset.TryParse(ims[0], out var ifModifiedSince))
                {
                    if (lm <= ifModifiedSince)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static string? NormalizeEtag(string? etag)
    {
        if (string.IsNullOrWhiteSpace(etag))
        {
            return null;
        }

        var trimmed = etag.Trim();

        if (trimmed.StartsWith("W/\"", StringComparison.Ordinal) && trimmed.EndsWith('"'))
        {
            return trimmed;
        }

        if (trimmed.StartsWith('"') && trimmed.EndsWith('"'))
        {
            return trimmed;
        }

        return $"\"{trimmed}\"";
    }
}