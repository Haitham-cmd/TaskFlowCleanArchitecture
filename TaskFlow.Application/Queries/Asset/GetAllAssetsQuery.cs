using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Asset
{
    public record GetAllAssetsQuery() : IRequest<IEnumerable<AssetEntity>>;

    public class GetAllAssetsQueryHandler(IAssetRepository assetRepository)
        : IRequestHandler<GetAllAssetsQuery, IEnumerable<AssetEntity>>
    {
        public async Task<IEnumerable<AssetEntity>> Handle(GetAllAssetsQuery request, CancellationToken cancellationToken)
        {
            return await assetRepository.GetAllAsync();
        }
    }
}
