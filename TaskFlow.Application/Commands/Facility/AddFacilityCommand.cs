using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Facility
{
    public record AddFacilityCommand(FacilityEntity Facility) : IRequest<FacilityEntity>;

    public class AddFacilityCommandHandler(IFacilityRepository facilityRepository)
        : IRequestHandler<AddFacilityCommand, FacilityEntity>
    {
        public async Task<FacilityEntity> Handle(AddFacilityCommand request, CancellationToken cancellationToken)
        {
            return await facilityRepository.AddAsync(request.Facility);
        }
    }
}
