using System.Security.Claims;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.API.Extensions;

/// <summary>Utilidades para leer la identidad del usuario autenticado.</summary>
public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id)
            ? id
            : throw new InvalidOperationException("El token no contiene un identificador de usuario válido.");
    }

    public static bool IsAdmin(this ClaimsPrincipal principal)
        => principal.IsInRole(UserRole.Admin.ToString());
}
