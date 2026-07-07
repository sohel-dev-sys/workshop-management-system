using Microsoft.AspNetCore.Identity;
using WorkshopMS.Domain.Entities;

namespace WorkshopMS.Infrastructure.Identity;

public class PasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string plainPassword)
    {
        return _hasher.HashPassword(user, plainPassword);
    }

    public bool Verify(User user, string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        return result == PasswordVerificationResult.Success;
    }
}