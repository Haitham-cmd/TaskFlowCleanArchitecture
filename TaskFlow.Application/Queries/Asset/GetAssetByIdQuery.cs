using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Asset
{
    public record GetAssetByIdQuery(Guid Id) : IRequest<AssetEntity?>;

    public class GetAssetByIdQueryHandler(IAssetRepository assetRepository)
        : IRequestHandler<GetAssetByIdQuery, AssetEntity?>
    {
        public async Task<AssetEntity?> Handle(GetAssetByIdQuery request, CancellationToken cancellationToken)
        {
            return await assetRepository.GetByIdAsync(request.Id);
        }
    }
}
