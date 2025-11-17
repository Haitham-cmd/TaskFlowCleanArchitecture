using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces
{
    public interface IAssetRepository
    {
        Task<AssetEntity?> GetByIdAsync(Guid id);
        Task<IEnumerable<AssetEntity>> GetAllAsync();
        Task<IEnumerable<AssetEntity>> GetByTypeAsync(string assetType);
        Task<IEnumerable<AssetEntity>> GetByStatusAsync(string status);
        Task<IEnumerable<AssetEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters);
        Task<IEnumerable<AssetEntity>> GetByFacilityAsync(Guid facilityId);
        Task<AssetEntity> AddAsync(AssetEntity asset);
        Task<AssetEntity> UpdateAsync(AssetEntity asset);
        Task<bool> DeleteAsync(Guid id);
    }
}
