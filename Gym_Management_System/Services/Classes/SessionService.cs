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

        public SessionService(ISessionRepository sessionRepository, IMapper mapper
            )
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionById(id);
            if (session is null) return false;
            return await _sessionRepository.Delete(session) > 0;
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
    }
}
