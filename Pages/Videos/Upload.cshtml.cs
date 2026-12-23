using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VideoPlatform.Models;
using VideoPlatform.Services;

namespace VideoPlatform.Pages.Videos;

// Un peu plus que la taille maximale, pour laisser la place aux autres champs du formulaire.
[RequestSizeLimit(VideoFiles.MaxBytes + 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = VideoFiles.MaxBytes + 1024 * 1024)]
public class UploadModel(DataStore store, VideoFiles files) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Choisis une vidéo.")]
    public IFormFile? Upload { get; set; }

    [BindProperty]
    [StringLength(100, ErrorMessage = "Le titre doit faire 100 caractères au maximum.")]
    public string? Title { get; set; }

    [BindProperty]
    [StringLength(2000, ErrorMessage = "La description doit faire 2000 caractères au maximum.")]
    public string? Description { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancel)
    {
        if (!ModelState.IsValid || Upload is null) return Page();

        if (Upload.Length > VideoFiles.MaxBytes)
            return Failure("Cette vidéo dépasse 500 Mo.");
        if (await VideoFiles.DetectExtensionAsync(Upload) is not { } extension)
            return Failure("Ce fichier n'est pas une vidéo MP4 ou WebM.");

        var title = string.IsNullOrWhiteSpace(Title)
            ? Path.GetFileNameWithoutExtension(Upload.FileName)
            : Title.Trim();
        var video = new Video
        {
            OwnerId = User.Id(),
            Title = title.Length > 100 ? title[..100] : title,
            Description = Description?.Trim() ?? "",
            Extension = extension,
            Size = Upload.Length,
        };

        await files.SaveAsync(video, Upload, cancel);
        if (!store.AddVideo(video))
        {
            files.Delete(video);
            return Failure("Il n'y a plus assez de place dans ton espace. Supprime une vidéo puis réessaie.");
        }
        return RedirectToPage("/Videos/Details", new { id = video.Id });
    }

    private PageResult Failure(string message)
    {
        ModelState.AddModelError(nameof(Upload), message);
        return Page();
    }
}
