using GymG01.Context;
using GymG01.Contexts.Configurations;
using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymG01.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShips, bool>> expression, CancellationToken cancellationToken = default)
        {
            return await dbContext.Memberships.AnyAsync(expression, cancellationToken);
        }

        Task<bool> IMemberShipRepository.AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}