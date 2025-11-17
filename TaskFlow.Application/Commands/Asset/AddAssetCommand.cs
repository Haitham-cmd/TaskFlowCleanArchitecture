using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands.Asset
{
    public record AddAssetCommand(AssetEntity Asset) : IRequest<AssetEntity>;

    public class AddAssetCommandHandler(IAssetRepository assetRepository)
        : IRequestHandler<AddAssetCommand, AssetEntity>
    {
        public async Task<AssetEntity> Handle(AddAssetCommand request, CancellationToken cancellationToken)
        {
            return await assetRepository.AddAsync(request.Asset);
        }
    }
}
