using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VideoPlatform.Models;
using VideoPlatform.Services;

namespace VideoPlatform.Pages.Account;

[EnableRateLimiting("account")]
public class RegisterModel(DataStore store, IPasswordHasher<User> hasher) : AccountPageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Entre ton nom.")]
    [StringLength(60, ErrorMessage = "Le nom doit faire 60 caractères au maximum.")]
    public string Name { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Entre ton e-mail.")]
    [EmailAddress(ErrorMessage = "Cet e-mail n'est pas valide.")]
    [StringLength(200, ErrorMessage = "Cet e-mail est trop long.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Choisis un mot de passe.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Le mot de passe doit faire entre 8 et 128 caractères.")]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = new User { Name = Name.Trim(), Email = DataStore.Normalize(Email) };
        user.PasswordHash = hasher.HashPassword(user, Password);
        if (!store.AddUser(user))
        {
            ModelState.AddModelError(nameof(Email), "Un compte existe déjà avec cet e-mail.");
            return Page();
        }

        await SignInAsync(user);
        return RedirectToPage("/Videos/Index");
    }
}
