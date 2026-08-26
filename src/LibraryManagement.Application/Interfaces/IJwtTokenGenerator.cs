using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Abstracción de la emisión de tokens JWT (implementada en la capa API).</summary>
public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
