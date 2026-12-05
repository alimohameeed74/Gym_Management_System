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
        private readonly ISessionRepository _sessionRepository;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper,
            ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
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

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(id, ct);
            if (trainer is null) return false;
            if(await _sessionRepository.AnyAsync(s => s.TrainerId == id && DateTime.Now < s.EndDate))
            {
                return false;
            }
            return await _trainerRepository.Delete(trainer, ct) > 0;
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

        public async Task<Trainer?> GetTrainerDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(id,ct);
            if (trainer is null) return null;
            return trainer;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerDetailsToUpdateByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(id, ct);
            if (trainer is null) return null;
            var trainerViewModel = _mapper.Map<Trainer, UpdateTrainerViewModel>(trainer);

            return trainerViewModel;
        }

        public async Task<bool> EditAsync(Trainer model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(m => m.Email == model.Email && m.Id != model.Id)
              || await _trainerRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id)) return false;
            return await _trainerRepository.Edit(model, ct) > 0;
        }
    }
}
