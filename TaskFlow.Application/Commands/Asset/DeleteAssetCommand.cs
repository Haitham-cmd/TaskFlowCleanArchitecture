using MediatR;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Asset
{
    public record DeleteAssetCommand(Guid Id) : IRequest<bool>;

    public class DeleteAssetCommandHandler(IAssetRepository assetRepository)
        : IRequestHandler<DeleteAssetCommand, bool>
    {
        public async Task<bool> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
        {
            return await assetRepository.DeleteAsync(request.Id);
        }
    }
}
