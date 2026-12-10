using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper,
            ITrainerRepository trainerRepository
            )
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

        public async Task<bool> AddAsync(Session model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(model.TrainerId, ct);
            if (trainer is null) return false;
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == model.TrainerId
                && s.StartDate < model.EndDate
                && s.EndDate > model.StartDate
            )) return false;
            var result = await _sessionRepository.Add(model,ct) > 0;
            if (result) return true;
            return false;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionById(id);
            if (session is null) return false;
            return await _sessionRepository.Delete(session) > 0;
        }

        public async Task<bool> EditAsync(Session updatedSession, CancellationToken ct = default)
        {

            if (updatedSession.StartDate > updatedSession.EndDate) return false;
            var trainer = await _trainerRepository.GetTrainerById(updatedSession.TrainerId);
            if (trainer is null) return false;
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == updatedSession.TrainerId
                && s.Id != updatedSession.Id
                && s.StartDate < updatedSession.EndDate
                && s.EndDate > updatedSession.StartDate
            )) return false;
            return await _sessionRepository.Edit(ct) > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GellAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessions(ct);
            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GellSessionByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionById(id, ct);
            if (session is null) return null;
            var session_ = _mapper.Map<Session, SessionDetailsViewModel>(session);
            return session_;
        }

        public async Task<Session?> GellSessionDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionById(id, ct);
            if (session is null) return null;
            return session;
        }

        public async Task<UpdateSessionViewModel?> GetSessionByIdToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionById(id, ct);
            if (session is null) return null;
            var mapper = _mapper.Map<Session, UpdateSessionViewModel>(session);
            return mapper;

        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerListAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainers(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectListViewModel>>(trainers);
        }
    }
}
