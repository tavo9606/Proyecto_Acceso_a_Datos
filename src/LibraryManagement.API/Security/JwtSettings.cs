namespace LibraryManagement.API.Security;

/// <summary>Configuración del token JWT (sección "Jwt" de appsettings.json).</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = null!;

    public string Audience { get; set; } = null!;

    /// <summary>Clave simétrica de firma; debe tener al menos 32 caracteres.</summary>
    public string Key { get; set; } = null!;

    public int ExpirationMinutes { get; set; } = 60;
}
