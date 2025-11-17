using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Facility
{
    public record GetFacilityByIdQuery(Guid Id) : IRequest<FacilityEntity?>;

    public class GetFacilityByIdQueryHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<GetFacilityByIdQuery, FacilityEntity?>
    {
        public async Task<FacilityEntity?> Handle(GetFacilityByIdQuery request, CancellationToken cancellationToken)
        {
            return await facilityRepository.GetByIdAsync(request.Id);
        }
    }
}
