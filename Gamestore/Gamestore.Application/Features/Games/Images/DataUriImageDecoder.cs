using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Features.Games.Validation;

namespace Gamestore.Application.Features.Games.Images;

public sealed class DataUriImageDecoder : IDataUriImageDecoder
{
    private static readonly byte[] PngSignature = [137, 80, 78, 71, 13, 10, 26, 10];

    public bool TryDecode(string? dataUri, out DecodedImage decoded, out string? error)
    {
        decoded = default!;
        error = null;

        if (string.IsNullOrWhiteSpace(dataUri))
        {
            error = "Image is empty.";
            return false;
        }

        if (!dataUri.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
        {
            error = "Image must be a valid image data URI.";
            return false;
        }

        var base64SeparatorIndex = dataUri.IndexOf(";base64,", StringComparison.OrdinalIgnoreCase);
        if (base64SeparatorIndex < 0)
        {
            error = "Image must be base64-encoded (missing ';base64,').";
            return false;
        }

        var contentType = dataUri["data:".Length..base64SeparatorIndex];
        if (!ImageValidationConstants.AllowedMimeTypes.Contains(contentType))
        {
            error = "Only PNG and JPEG images are supported.";
            return false;
        }

        var payloadStart = base64SeparatorIndex + ";base64,".Length;
        if (payloadStart >= dataUri.Length)
        {
            error = "Image base64 payload is missing.";
            return false;
        }

        var payload = dataUri[payloadStart..];

        if (payload.Length > ImageValidationConstants.MaxBase64Chars)
        {
            error = "Image is too large.";
            return false;
        }

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(payload);
        }
        catch
        {
            error = "Image payload is not valid base64.";
            return false;
        }

        if (bytes.Length is 0 or > ImageValidationConstants.MaxImageBytes)
        {
            error = "Image is too large.";
            return false;
        }

        if (contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase))
        {
            if (!HasPngSignature(bytes))
            {
                error = "Image content does not match PNG format.";
                return false;
            }
        }
        else if (contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) ||
                 contentType.Equals("image/jpg", StringComparison.OrdinalIgnoreCase))
        {
            if (!HasJpegSignature(bytes))
            {
                error = "Image content does not match JPEG format.";
                return false;
            }

            contentType = "image/jpeg";
        }

        decoded = new DecodedImage(bytes, contentType);
        return true;
    }

    public DecodedImage Decode(string dataUri)
    {
        if (!TryDecode(dataUri, out var decoded, out var error))
        {
            throw new ArgumentException(error ?? "Invalid image.", nameof(dataUri));
        }

        return decoded;
    }

    private static bool HasPngSignature(byte[] bytes)
    {
        if (bytes.Length < PngSignature.Length)
        {
            return false;
        }

        for (var i = 0; i < PngSignature.Length; i++)
        {
            if (bytes[i] != PngSignature[i])
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasJpegSignature(byte[] bytes)
    {
        if (bytes.Length < 4)
        {
            return false;
        }

        if (bytes[0] != 0xFF || bytes[1] != 0xD8)
        {
            return false;
        }

        var last = bytes.Length - 1;
        if (bytes[last - 1] != 0xFF || bytes[last] != 0xD9)
        {
            return false;
        }

        return true;
    }
}
