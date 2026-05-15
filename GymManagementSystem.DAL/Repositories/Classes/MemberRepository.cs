using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    // Same Implementation For Each Repository
    internal class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Add(Member member)
        {
            _dbContext.Members.Add(member);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Member member)
        {
            _dbContext.Members.Remove(member);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Member>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FindAsync(id, ct);
        }

        public async Task<int> Update(Member member)
        {
            _dbContext.Members.Update(member);
            return await _dbContext.SaveChangesAsync();
        }
    }
}
