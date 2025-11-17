using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Location
{
    public record GetAllLocationsQuery() : IRequest<IEnumerable<LocationEntity>>;

    public class GetAllLocationsQueryHandler(ILocationRepository locationRepository)
        : IRequestHandler<GetAllLocationsQuery, IEnumerable<LocationEntity>>
    {
        public async Task<IEnumerable<LocationEntity>> Handle(GetAllLocationsQuery request, CancellationToken cancellationToken)
        {
            return await locationRepository.GetAllAsync();
        }
    }
}
