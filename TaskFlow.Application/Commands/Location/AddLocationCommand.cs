using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Location
{
    public record AddLocationCommand(LocationEntity Location) : IRequest<LocationEntity>;

    public class AddLocationCommandHandler(ILocationRepository locationRepository)
        : IRequestHandler<AddLocationCommand, LocationEntity>
    {
        public async Task<LocationEntity> Handle(AddLocationCommand request, CancellationToken cancellationToken)
        {
            return await locationRepository.AddAsync(request.Location);
        }
    }
}
