using Microsoft.AspNetCore.Identity;

namespace SmartInventory.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(IdentityUser user, IList<string> roles);
}
