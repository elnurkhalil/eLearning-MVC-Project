using Microsoft.AspNetCore.Http;

namespace eLearning_MVC.Helpers.Files;

public sealed class ImageUploadHelper
{
    private readonly ILogger<ImageUploadHelper> _logger;

    public ImageUploadHelper(ILogger<ImageUploadHelper> logger)
    {
        _logger = logger;
    }

    private const long MaxFileSize = 5 * 1024 * 1024;
    public static string UploadRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "eLearningStudio", "uploads");

    public void Validate(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return;

        if (file.Length > MaxFileSize)
            throw new InvalidDataException("The image must be 5 MB or smaller.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".gif"))
            throw new InvalidDataException("Only JPG, PNG, WEBP, and GIF images are allowed.");

        using var stream = file.OpenReadStream();
        Span<byte> header = stackalloc byte[12];
        var read = stream.Read(header);

        var valid = extension switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".gif" => read >= 6 && (header[..6].SequenceEqual("GIF87a"u8) || header[..6].SequenceEqual("GIF89a"u8)),
            ".webp" => read >= 12 && header[..4].SequenceEqual("RIFF"u8) && header.Slice(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };

        if (!valid)
            throw new InvalidDataException("The file does not match the selected image format.");
    }

    public async Task<string?> SaveAsync(IFormFile? file, string folder, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            return null;

        Validate(file);

        if (string.IsNullOrWhiteSpace(folder) || folder.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            throw new ArgumentException("Invalid upload folder.", nameof(folder));


        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var uploadDirectory = Path.Combine(UploadRoot, folder);
        Directory.CreateDirectory(uploadDirectory);

        var destination = Path.Combine(uploadDirectory, fileName);
        try
        {
            await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            DeleteSafely($"/uploads/{folder}/{fileName}");
            throw;
        }

        return $"/uploads/{folder}/{fileName}";
    }

    public void DeleteSafely(string? imageUrl)
    {
        try
        {
            DeleteManaged(imageUrl);
        }
        catch (IOException error)
        {
            _logger.LogWarning(error, "Could not remove an uploaded image");
        }
        catch (UnauthorizedAccessException error)
        {
            _logger.LogWarning(error, "Could not remove an uploaded image");
        }
    }

    public void DeleteManaged(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return;

        var normalized = imageUrl.Replace('\\', '/');
        if (normalized.StartsWith("~/", StringComparison.Ordinal))
            normalized = normalized[1..];

        if (!normalized.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            return;


        var uploadsRoot = Path.GetFullPath(UploadRoot);
        var candidate = Path.GetFullPath(Path.Combine(UploadRoot, normalized[9..].Replace('/', Path.DirectorySeparatorChar)));
        var allowedPrefix = uploadsRoot + Path.DirectorySeparatorChar;

        if (candidate.StartsWith(allowedPrefix, StringComparison.OrdinalIgnoreCase) && File.Exists(candidate))
            File.Delete(candidate);
    }
}
