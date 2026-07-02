using LoginRegisterSystem.Domain.Entities;

namespace LoginRegisterSystem.Application.Common.Interfaces
{
    public interface IJwtTokenProvider
    {
        string GenerateToken(User user);
    }
}
