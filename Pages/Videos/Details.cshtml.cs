using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VideoPlatform.Models;
using VideoPlatform.Services;

namespace VideoPlatform.Pages.Videos;

public class DetailsModel(DataStore store, VideoFiles files) : PageModel
{
    public Video Video { get; private set; } = null!;

    [BindProperty]
    [Required(ErrorMessage = "Entre un titre.")]
    [StringLength(100, ErrorMessage = "Le titre doit faire 100 caractères au maximum.")]
    public string Title { get; set; } = "";

    [BindProperty]
    [StringLength(2000, ErrorMessage = "La description doit faire 2000 caractères au maximum.")]
    public string? Description { get; set; }

    [TempData]
    public string? Message { get; set; }

    public IActionResult OnGet(Guid id)
    {
        if (store.FindVideo(id, User.Id()) is not { } video) return NotFound();
        Video = video;
        Title = video.Title;
        Description = video.Description;
        return Page();
    }

    public IActionResult OnPostEdit(Guid id)
    {
        if (store.FindVideo(id, User.Id()) is not { } video) return NotFound();
        Video = video;
        if (!ModelState.IsValid) return Page();

        store.UpdateVideo(id, User.Id(), Title.Trim(), Description?.Trim() ?? "");
        Message = "Modifications enregistrées.";
        return RedirectToPage(new { id });
    }

    public IActionResult OnPostDelete(Guid id)
    {
        if (store.RemoveVideo(id, User.Id()) is not { } video) return NotFound();
        files.Delete(video);
        return RedirectToPage("/Videos/Index");
    }
}
