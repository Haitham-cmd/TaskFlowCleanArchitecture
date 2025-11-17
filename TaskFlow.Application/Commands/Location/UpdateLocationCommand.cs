using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Location
{
    public record UpdateLocationCommand(LocationEntity Location) : IRequest<LocationEntity>;

    public class UpdateLocationCommandHandler(ILocationRepository locationRepository)
        : IRequestHandler<UpdateLocationCommand, LocationEntity>
    {
        public async Task<LocationEntity> Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
        {
            return await locationRepository.UpdateAsync(request.Location);
        }
    }
}
