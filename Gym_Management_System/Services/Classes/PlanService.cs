using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Plans;

namespace Gym_Management_System.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMapper mapper, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var plans =await  _planRepository.GellAll(ct);
            return _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);

        }

        public async Task<EditViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan is null || !plan.IsActive ||
                await _membershipRepository.AnyAsync(m =>
            m.PlanId == id && DateTime.Now < m.EndDate
            , ct)
                )
            {
                return null;
            }
            return _mapper.Map<Plan, EditViewModel>(plan);
        }
        public async Task<Plan?> GetPlanDetailsAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan is null )
            {
                return null;
            }
            return plan;
        }

        public async Task<bool> UpdateAsync(CancellationToken ct = default)
        {
            return await _planRepository.Update(ct) > 0;
        }
    }
}
