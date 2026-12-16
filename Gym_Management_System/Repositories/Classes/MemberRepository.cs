using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _dbContext;

        public MemberRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembers(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync();
        }



        public async Task<Member?> GetMemberById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.Memberships
                .Where(mp => mp.EndDate > DateTime.Now)
                .OrderByDescending(mp => mp.StartDate)
                .Take(1)
                ).ThenInclude(mp => mp.Plan
                ).FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<int> Add(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await Update(ct);
        }
        public async Task<int> Delete(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await Update(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(expression, ct);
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

        public async Task<int> Edit(Member updatedMember, CancellationToken ct = default)
        {
            _dbContext.Members.Update(updatedMember);
            return await Update(ct);
        }

        public async Task<int> CountAsync(Expression<Func<Member, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _dbContext.Members.CountAsync() : await _dbContext.Members.CountAsync(expression , ct);
        }
    }
}
