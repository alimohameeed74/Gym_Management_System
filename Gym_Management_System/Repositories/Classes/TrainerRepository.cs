using Gym_Management_System.Contexts;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly AppDbContext _dbContext;

        public TrainerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Trainer>> GetAllTrainers(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(); 
        }

        public async Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.FindAsync([id], ct);
        }
    }
}
