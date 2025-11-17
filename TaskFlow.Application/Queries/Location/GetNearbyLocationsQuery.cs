using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Location
{
    public record GetNearbyLocationsQuery(double Longitude, double Latitude, double RadiusInMeters)
        : IRequest<IEnumerable<LocationEntity>>;

    public class GetNearbyLocationsQueryHandler(ILocationRepository locationRepository)
        : IRequestHandler<GetNearbyLocationsQuery, IEnumerable<LocationEntity>>
    {
        public async Task<IEnumerable<LocationEntity>> Handle(GetNearbyLocationsQuery request, CancellationToken cancellationToken)
        {
            return await locationRepository.GetNearbyAsync(request.Longitude, request.Latitude, request.RadiusInMeters);
        }
    }
}
