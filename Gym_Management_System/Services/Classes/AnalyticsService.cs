using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Home;

namespace Gym_Management_System.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly ITrainerRepository _trainerRepository;

        public AnalyticsService(IMemberRepository memberRepository
            , ISessionRepository sessionRepository,
            IMembershipRepository membershipRepository,
            IPlanRepository planRepository,
            ITrainerRepository trainerRepository)
        {
            _memberRepository = memberRepository;
            _sessionRepository = sessionRepository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _trainerRepository = trainerRepository;
        }
        public async Task<AnalyticsViewModel> GetData(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(
                m => m.Memberships.Any(mp => mp.EndDate > now && mp.StartDate <= now), ct),
                ActivePlans = await _planRepository.CountAsync(p => p.IsActive, ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate < now,ct:ct),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now,ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now,ct)
            };
        }
    }
}
