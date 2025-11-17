using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Location
{
    public record GetLocationByIdQuery(Guid Id) : IRequest<LocationEntity?>;

    public class GetLocationByIdQueryHandler(ILocationRepository locationRepository)
        : IRequestHandler<GetLocationByIdQuery, LocationEntity?>
    {
        public async Task<LocationEntity?> Handle(GetLocationByIdQuery request, CancellationToken cancellationToken)
        {
            return await locationRepository.GetByIdAsync(request.Id);
        }
    }
}
