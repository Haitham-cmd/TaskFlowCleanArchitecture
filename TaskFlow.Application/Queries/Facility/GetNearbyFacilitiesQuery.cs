using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Facility
{
    public record GetNearbyFacilitiesQuery(double Longitude, double Latitude, double RadiusInMeters)
        : IRequest<IEnumerable<FacilityEntity>>;

    public class GetNearbyFacilitiesQueryHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<GetNearbyFacilitiesQuery, IEnumerable<FacilityEntity>>
    {
        public async Task<IEnumerable<FacilityEntity>> Handle(GetNearbyFacilitiesQuery request, CancellationToken cancellationToken)
        {
            return await facilityRepository.GetNearbyAsync(request.Longitude, request.Latitude, request.RadiusInMeters);
        }
    }
}
