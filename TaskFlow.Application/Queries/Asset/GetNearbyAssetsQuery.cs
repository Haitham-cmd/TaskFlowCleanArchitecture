using MediatR;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Queries.Asset
{
    public record GetNearbyAssetsQuery(double Longitude, double Latitude, double RadiusInMeters)
        : IRequest<IEnumerable<AssetEntity>>;

    public class GetNearbyAssetsQueryHandler(IAssetRepository assetRepository)
        : IRequestHandler<GetNearbyAssetsQuery, IEnumerable<AssetEntity>>
    {
        public async Task<IEnumerable<AssetEntity>> Handle(GetNearbyAssetsQuery request, CancellationToken cancellationToken)
        {
            return await assetRepository.GetNearbyAsync(request.Longitude, request.Latitude, request.RadiusInMeters);
        }
    }
}
