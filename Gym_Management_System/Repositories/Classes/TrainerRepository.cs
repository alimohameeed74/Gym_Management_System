using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly AppDbContext _dbContext;

        public TrainerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Add(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await Update(ct);
        }

        public async Task<int> Delete(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await Update(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainers(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(); 
        }

        public async Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.FindAsync([id], ct);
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

        public async Task<int> Edit(Trainer updatedTrainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Update(updatedTrainer);
            return await Update(ct);
        }

        public async Task<int> CountAsync(Expression<Func<Trainer, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _dbContext.Trainers.CountAsync() : await _dbContext.Trainers.CountAsync(expression, ct);
        }
    }
}
