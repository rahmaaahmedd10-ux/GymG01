using GymG01.Entities;
using System.Linq.Expressions;

namespace GymG01.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShips, bool>> expression, CancellationToken ct = default);
    }
}