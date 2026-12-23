namespace VideoPlatform.Models;

public class Video
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid OwnerId { get; init; }
    public required string Title { get; set; }
    public string Description { get; set; } = "";

    /// <summary>« .mp4 » ou « .webm ».</summary>
    public required string Extension { get; init; }
    public required long Size { get; init; }
    public DateTime UploadedAt { get; init; } = DateTime.UtcNow;

    public string ContentType => Extension == ".webm" ? "video/webm" : "video/mp4";
}
