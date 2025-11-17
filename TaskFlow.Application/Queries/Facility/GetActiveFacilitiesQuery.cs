using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Facility
{
    public record GetActiveFacilitiesQuery() : IRequest<IEnumerable<FacilityEntity>>;

    public class GetActiveFacilitiesQueryHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<GetActiveFacilitiesQuery, IEnumerable<FacilityEntity>>
    {
        public async Task<IEnumerable<FacilityEntity>> Handle(GetActiveFacilitiesQuery request, CancellationToken cancellationToken)
        {
            return await facilityRepository.GetActiveAsync();
        }
    }
}
