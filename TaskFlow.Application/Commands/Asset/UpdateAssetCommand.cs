using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Asset
{
    public record UpdateAssetCommand(AssetEntity Asset) : IRequest<AssetEntity>;

    public class UpdateAssetCommandHandler(IAssetRepository assetRepository)
        : IRequestHandler<UpdateAssetCommand, AssetEntity>
    {
        public async Task<AssetEntity> Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
        {
            return await assetRepository.UpdateAsync(request.Asset);
        }
    }
}
