using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class SessionRepository:ISessionRepository
    {
        private readonly AppDbContext _dbContext;

        public SessionRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Add(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Add(session);
            return await Update(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(expression, ct);
        }

        public async Task<int> Delete(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Remove(session);
            return await Update(ct);
        }

        public async Task<int> Edit(CancellationToken ct = default)
        {
            return await Update(ct);
        }

        public async Task<IEnumerable<Session>> GetAllSessions(CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                .Include(s => s.Trainer).ToListAsync();
        }

        public async Task<Session?> GetSessionById(int id, CancellationToken ct = default)
        {
            var session = await _dbContext.Sessions.Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (session is null) return null;
            return session;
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

        public async Task<int> CountAsync(Expression<Func<Session, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _dbContext.Sessions.CountAsync() : await _dbContext.Sessions.CountAsync(expression, ct);
        }
    }
}
