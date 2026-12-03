using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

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

    }
}
