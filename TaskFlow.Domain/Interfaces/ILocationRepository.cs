using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces
{
    public interface ILocationRepository
    {
        Task<LocationEntity?> GetByIdAsync(Guid id);
        Task<IEnumerable<LocationEntity>> GetAllAsync();
        Task<IEnumerable<LocationEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters);
        Task<LocationEntity> AddAsync(LocationEntity location);
        Task<LocationEntity> UpdateAsync(LocationEntity location);
        Task<bool> DeleteAsync(Guid id);
    }
}
