using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VideoPlatform.Models;
using VideoPlatform.Services;

namespace VideoPlatform.Pages.Account;

[EnableRateLimiting("account")]
public class LoginModel(DataStore store, IPasswordHasher<User> hasher) : AccountPageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Entre ton e-mail.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Entre ton mot de passe.")]
    public string Password { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = store.FindUser(Email);
        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, Password) == PasswordVerificationResult.Failed)
        {
            // Même message dans les deux cas, pour ne pas révéler quels e-mails existent.
            ModelState.AddModelError("", "E-mail ou mot de passe incorrect.");
            return Page();
        }

        await SignInAsync(user);
        // IsLocalUrl empêche une redirection vers un autre site.
        return Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl) : RedirectToPage("/Videos/Index");
    }
}
