using MediatR;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Location
{
    public record DeleteLocationCommand(Guid Id) : IRequest<bool>;

    public class DeleteLocationCommandHandler(ILocationRepository locationRepository)
        : IRequestHandler<DeleteLocationCommand, bool>
    {
        public async Task<bool> Handle(DeleteLocationCommand request, CancellationToken cancellationToken)
        {
            return await locationRepository.DeleteAsync(request.Id);
        }
    }
}
