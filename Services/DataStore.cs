using System.Text.Json;
using Microsoft.Extensions.Options;
using VideoPlatform.Models;

namespace VideoPlatform.Services;

/// <summary>
/// Enregistre les comptes et les fiches des vidéos dans App_Data/data.json.
/// Un verrou protège les accès, car plusieurs requêtes arrivent en même temps.
/// Chaque recherche de vidéo demande le propriétaire : personne ne peut lire
/// ou modifier la vidéo d'un autre.
/// </summary>
public class DataStore
{
    private class Data
    {
        public List<User> Users { get; init; } = [];
        public List<Video> Videos { get; init; } = [];
    }

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    private readonly Lock _lock = new();
    private readonly string _file;
    private readonly long _quota;
    private readonly Data _data;

    public DataStore(IWebHostEnvironment env, IOptions<StorageOptions> options)
    {
        var folder = Path.Combine(env.ContentRootPath, options.Value.Folder);
        Directory.CreateDirectory(folder);
        _file = Path.Combine(folder, "data.json");
        _quota = options.Value.QuotaBytes;
        _data = File.Exists(_file)
            ? JsonSerializer.Deserialize<Data>(File.ReadAllText(_file)) ?? new Data()
            : new Data();
    }

    public User? FindUser(string email)
    {
        lock (_lock) return _data.Users.Find(u => u.Email == Normalize(email));
    }

    /// <summary>Renvoie false si l'e-mail est déjà utilisé.</summary>
    public bool AddUser(User user)
    {
        lock (_lock)
        {
            if (_data.Users.Exists(u => u.Email == user.Email)) return false;
            _data.Users.Add(user);
            Save();
            return true;
        }
    }

    public List<Video> VideosOf(Guid ownerId)
    {
        lock (_lock)
            return [.. _data.Videos.Where(v => v.OwnerId == ownerId).OrderByDescending(v => v.UploadedAt)];
    }

    public long UsedBytes(Guid ownerId)
    {
        lock (_lock) return _data.Videos.Where(v => v.OwnerId == ownerId).Sum(v => v.Size);
    }

    public Video? FindVideo(Guid id, Guid ownerId)
    {
        lock (_lock) return _data.Videos.Find(v => v.Id == id && v.OwnerId == ownerId);
    }

    /// <summary>Renvoie false si l'espace de l'utilisateur est insuffisant.</summary>
    public bool AddVideo(Video video)
    {
        lock (_lock)
        {
            if (UsedBytes(video.OwnerId) + video.Size > _quota) return false;
            _data.Videos.Add(video);
            Save();
            return true;
        }
    }

    public bool UpdateVideo(Guid id, Guid ownerId, string title, string description)
    {
        lock (_lock)
        {
            if (FindVideo(id, ownerId) is not { } video) return false;
            video.Title = title;
            video.Description = description;
            Save();
            return true;
        }
    }

    /// <summary>Retire la fiche et la renvoie, pour pouvoir supprimer le fichier.</summary>
    public Video? RemoveVideo(Guid id, Guid ownerId)
    {
        lock (_lock)
        {
            if (FindVideo(id, ownerId) is not { } video) return null;
            _data.Videos.Remove(video);
            Save();
            return video;
        }
    }

    public static string Normalize(string email) => email.Trim().ToLowerInvariant();

    /// <summary>Écrit à côté puis remplace : une coupure ne laisse pas un fichier à moitié écrit.</summary>
    private void Save()
    {
        var temp = _file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(_data, Json));
        File.Move(temp, _file, overwrite: true);
    }
}
