using MediatR;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Facility
{
    public record DeleteFacilityCommand(Guid Id) : IRequest<bool>;

    public class DeleteFacilityCommandHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<DeleteFacilityCommand, bool>
    {
        public async Task<bool> Handle(DeleteFacilityCommand request, CancellationToken cancellationToken)
        {
            return await facilityRepository.DeleteAsync(request.Id);
        }
    }
}
