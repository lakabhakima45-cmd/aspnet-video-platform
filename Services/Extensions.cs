using System.Globalization;
using System.Security.Claims;

namespace VideoPlatform.Services;

public static class Extensions
{
    /// <summary>Identifiant de l'utilisateur connecté, lu dans son cookie signé.</summary>
    public static Guid Id(this ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Taille lisible, par exemple « 12,5 Mo ».</summary>
    public static string ToSize(this long bytes)
    {
        string[] units = ["o", "Ko", "Mo", "Go"];
        double value = bytes;
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return value.ToString("0.#", CultureInfo.GetCultureInfo("fr-FR")) + " " + units[unit];
    }
}
