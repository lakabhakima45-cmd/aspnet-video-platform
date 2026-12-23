using Microsoft.Extensions.Options;
using VideoPlatform.Models;

namespace VideoPlatform.Services;

/// <summary>
/// Gère les fichiers vidéo sur le disque. Ils sont hors de wwwroot, donc
/// inaccessibles sans passer par l'adresse protégée /media/{id}.
/// </summary>
public class VideoFiles
{
    /// <summary>Taille maximale d'une vidéo : 500 Mo.</summary>
    public const long MaxBytes = 500L * 1024 * 1024;

    private readonly string _folder;
    private readonly ILogger<VideoFiles> _logger;

    public VideoFiles(IWebHostEnvironment env, IOptions<StorageOptions> options, ILogger<VideoFiles> logger)
    {
        _folder = Path.Combine(env.ContentRootPath, options.Value.Folder, "videos");
        _logger = logger;
        Directory.CreateDirectory(_folder);
    }

    // Le nom sur le disque vient de l'identifiant, jamais du nom envoyé par l'utilisateur.
    private string PathOf(Video video) => Path.Combine(_folder, video.Id + video.Extension);

    /// <summary>
    /// Vérifie le début du fichier, car un nom en « .mp4 » ne prouve rien.
    /// Renvoie l'extension, ou null si ce n'est pas un MP4 ou un WebM.
    /// </summary>
    public static async Task<string?> DetectExtensionAsync(IFormFile file)
    {
        var start = new byte[12];
        await using var stream = file.OpenReadStream();
        if (await stream.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false) < start.Length)
            return null;

        return Path.GetExtension(file.FileName).ToLowerInvariant() switch
        {
            ".mp4" when start.AsSpan(4, 4).SequenceEqual("ftyp"u8) => ".mp4",
            ".webm" when start.AsSpan(0, 4).SequenceEqual((byte[])[0x1A, 0x45, 0xDF, 0xA3]) => ".webm",
            _ => null,
        };
    }

    public async Task SaveAsync(Video video, IFormFile file, CancellationToken cancel)
    {
        try
        {
            await using var target = new FileStream(PathOf(video), FileMode.CreateNew);
            await file.CopyToAsync(target, cancel);
        }
        catch
        {
            Delete(video);
            throw;
        }
    }

    /// <summary>FileShare.Delete permet de supprimer une vidéo en cours de lecture sous Windows.</summary>
    public Stream? Open(Video video)
    {
        var path = PathOf(video);
        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete)
            : null;
    }

    public void Delete(Video video)
    {
        try
        {
            File.Delete(PathOf(video));
        }
        catch (IOException e)
        {
            _logger.LogWarning(e, "Fichier de la vidéo {Id} non supprimé", video.Id);
        }
    }
}
