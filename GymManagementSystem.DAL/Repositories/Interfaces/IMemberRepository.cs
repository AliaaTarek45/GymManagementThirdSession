using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    // Show How Code Of Repository Is Duplicated For Each Entity -> Generic Repository
    public interface IMemberRepository
    {
        Task<int> Add(Member member);
        public Task<int> Update(Member member);
        public Task<int> Delete(Member member);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Member>> GetAllAsync(bool tracking = false, CancellationToken ct = default);
    }
}
