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
        public async Task<IEnumerable<SessionViewModel>> GellAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessions(ct);
            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }
    }
}
