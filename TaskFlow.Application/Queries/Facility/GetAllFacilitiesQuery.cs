using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Facility
{
    public record GetAllFacilitiesQuery() : IRequest<IEnumerable<FacilityEntity>>;

    public class GetAllFacilitiesQueryHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<GetAllFacilitiesQuery, IEnumerable<FacilityEntity>>
    {
        public async Task<IEnumerable<FacilityEntity>> Handle(GetAllFacilitiesQuery request, CancellationToken cancellationToken)
        {
            return await facilityRepository.GetAllAsync();
        }
    }
}
