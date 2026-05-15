
using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        public Task<int> Add(Plan plan);
        public Task<int> Update(Plan plan);
        public Task<int> Delete(Plan plan);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default);

    }
}
