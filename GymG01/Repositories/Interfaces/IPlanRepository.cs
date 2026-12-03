using GymG01.Entities;

namespace GymG01.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken cancellationToken = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}