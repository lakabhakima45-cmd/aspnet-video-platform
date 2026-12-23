namespace VideoPlatform.Services;

/// <summary>Section « Storage » de appsettings.json.</summary>
public class StorageOptions
{
    public string Folder { get; set; } = "App_Data";
    public long QuotaMegabytes { get; set; } = 2048;
    public long QuotaBytes => QuotaMegabytes * 1024 * 1024;
}
