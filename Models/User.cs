namespace VideoPlatform.Models;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }

    /// <summary>Toujours en minuscules : sert d'identifiant de connexion.</summary>
    public required string Email { get; init; }

    /// <summary>Empreinte du mot de passe. Le mot de passe lui-même n'est jamais enregistré.</summary>
    public string PasswordHash { get; set; } = "";
}
