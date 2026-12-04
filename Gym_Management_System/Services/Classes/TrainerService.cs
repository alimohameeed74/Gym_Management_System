using AutoMapper;
using AutoMapper.Execution;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Trainers;

namespace Gym_Management_System.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel trainer, CancellationToken ct = default)
        {
            var isOldEnough = trainer.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == trainer.Email)
                || await _trainerRepository.AnyAsync(t => t.Phone == trainer.Phone)) return false;
            var trainer_ = _mapper.Map<CreateTrainerViewModel, Trainer>(trainer);
            var result = await _trainerRepository.Add(trainer_, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var trainers =  await _trainerRepository.GetAllTrainers(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);

        }
        public async Task<TrainerViewModel?> GetByIdAsync(int id,CancellationToken ct = default)
        {
            var trainer =  await _trainerRepository.GetTrainerById(id,ct);
            if (trainer is null) return null;
            return _mapper.Map<Trainer, TrainerViewModel>(trainer);

        }
    }
}
