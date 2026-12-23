using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using VideoPlatform.Models;
using VideoPlatform.Services;

namespace VideoPlatform.Pages.Videos;

public class IndexModel(DataStore store, IOptions<StorageOptions> options) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }

    public List<Video> Videos { get; private set; } = [];
    public long Used { get; private set; }
    public long Quota { get; } = options.Value.QuotaBytes;

    public void OnGet()
    {
        Used = store.UsedBytes(User.Id());
        IEnumerable<Video> videos = store.VideosOf(User.Id());

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var text = Search.Trim();
            videos = videos.Where(v =>
                v.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                v.Description.Contains(text, StringComparison.CurrentCultureIgnoreCase));
        }

        // Par défaut, la plus récente en premier.
        Videos = [.. Sort switch
        {
            "titre" => videos.OrderBy(v => v.Title, StringComparer.CurrentCultureIgnoreCase),
            "taille" => videos.OrderByDescending(v => v.Size),
            _ => videos,
        }];
    }
}
