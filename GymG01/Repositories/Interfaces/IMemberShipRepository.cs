using GymG01.Contexts.Configurations;
using System.Linq.Expressions;

namespace GymG01.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {

        Task<bool> AnyAsync(Expression<Func<Membership , bool>> expression , CancellationToken ct = default);
    }
}
