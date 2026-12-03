using GymG01.Context;
using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymG01.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Plans.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken cancellationToken = default)
        {
            return await dbContext.Memberships.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, cancellationToken);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}