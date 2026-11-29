
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace DarCaftan.API.Services;

public class CloudinaryService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(Cloudinary cloudinary)
    {
        _cloudinary = cloudinary;
    }

    public async Task<(string ImageUrl, string PublicId)> UploadImageAsync(
        IFormFile image,
        string folder)
    {
        await using var stream = image.OpenReadStream();

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(image.FileName, stream),
            Folder = folder,
            UseFilename = true,
            UniqueFilename = true
        };

        var result = await _cloudinary.UploadAsync(uploadParams);

        if (result.Error != null)
        {
            throw new InvalidOperationException(result.Error.Message);
        }

        return (
            result.SecureUrl.ToString(),
            result.PublicId
        );
    }

    public async Task DeleteImageAsync(string publicId)
    {
        var deletionParams = new DeletionParams(publicId);

        var result = await _cloudinary.DestroyAsync(deletionParams);

        if (result.Error != null)
        {
            throw new InvalidOperationException(result.Error.Message);
        }
    }
}
