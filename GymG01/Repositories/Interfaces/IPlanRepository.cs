using GymG01.Entities;

namespace GymG01.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<string?> GetAllAsync();
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
    }

}