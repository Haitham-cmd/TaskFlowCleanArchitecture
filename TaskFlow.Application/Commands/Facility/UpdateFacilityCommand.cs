using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Facility
{
    public record UpdateFacilityCommand(FacilityEntity Facility) : IRequest<FacilityEntity>;

    public class UpdateFacilityCommandHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<UpdateFacilityCommand, FacilityEntity>
    {
        public async Task<FacilityEntity> Handle(UpdateFacilityCommand request, CancellationToken cancellationToken)
        {
            return await facilityRepository.UpdateAsync(request.Facility);
        }
    }
}
