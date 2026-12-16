using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _dbContext;

        public PlanRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GellAll(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id],cancellationToken:ct);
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

        public async Task<int> CountAsync(Expression<Func<Plan, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _dbContext.Plans.CountAsync() : await _dbContext.Plans.CountAsync(expression, ct);
        }

    }
}
