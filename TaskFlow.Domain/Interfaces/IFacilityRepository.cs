using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces
{
    public interface IFacilityRepository
    {
        Task<FacilityEntity?> GetByIdAsync(Guid id);
        Task<IEnumerable<FacilityEntity>> GetAllAsync();
        Task<IEnumerable<FacilityEntity>> GetByTypeAsync(string facilityType);
        Task<IEnumerable<FacilityEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters);
        Task<IEnumerable<FacilityEntity>> GetActiveAsync();
        Task<FacilityEntity> AddAsync(FacilityEntity facility);
        Task<FacilityEntity> UpdateAsync(FacilityEntity facility);
        Task<bool> DeleteAsync(Guid id);
    }
}
