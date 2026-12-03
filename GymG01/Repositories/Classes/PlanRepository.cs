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

        public Task<string?> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }
    }
}