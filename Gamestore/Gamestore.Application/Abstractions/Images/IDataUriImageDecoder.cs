namespace Gamestore.Application.Abstractions.Images;

public interface IDataUriImageDecoder
{
    bool TryDecode(string? dataUri, out DecodedImage decoded, out string? error);

    DecodedImage Decode(string dataUri);
}

public sealed record DecodedImage(
    byte[] Bytes,
    string ContentType);