using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly AppDbContext _dbContext;

        public MembershipRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Add(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Add(membership);
            return await Update(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(expression, ct);
        }

        public async Task<int> Delete(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Remove(membership);
            return await Update(ct);
        }

        public async Task<IEnumerable<Membership>> GetAllMemberships(CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Include(mp => mp.Member)
                .Include(mp => mp.Plan)
                .ToListAsync();
        }

        public async Task<Membership?> GetMembershipById(int memberId,int planId,CancellationToken ct = default)
        {
            var membership = await _dbContext.Memberships.FindAsync([memberId, planId]);
            if (membership is null) return null;
            return membership;
        }

        public async Task<int> Update(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<Membership, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _dbContext.Memberships.CountAsync() : await _dbContext.Memberships.CountAsync(expression, ct);
        }
    }
}
