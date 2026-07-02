using Microsoft.EntityFrameworkCore;
using LoginRegisterSystem.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
