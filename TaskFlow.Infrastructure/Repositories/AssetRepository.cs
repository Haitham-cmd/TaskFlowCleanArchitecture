using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AppDbContext _context;
        private const int SRID = 4326; // WGS84 - Standard GPS coordinate system

        public AssetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AssetEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Assets.FindAsync(id);
        }

        public async Task<IEnumerable<AssetEntity>> GetAllAsync()
        {
            return await _context.Assets.ToListAsync();
        }

        public async Task<IEnumerable<AssetEntity>> GetByTypeAsync(string assetType)
        {
            return await _context.Assets
                .Where(a => a.AssetType == assetType)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetEntity>> GetByStatusAsync(string status)
        {
            return await _context.Assets
                .Where(a => a.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters)
        {
            var point = new Point(longitude, latitude) { SRID = SRID };

            return await _context.Assets
                .Where(a => a.Location.Distance(point) <= radiusInMeters)
                .OrderBy(a => a.Location.Distance(point))
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetEntity>> GetByFacilityAsync(Guid facilityId)
        {
            return await _context.Assets
                .Where(a => a.FacilityId == facilityId)
                .ToListAsync();
        }

        public async Task<AssetEntity> AddAsync(AssetEntity asset)
        {
            asset.Location.SRID = SRID;
            await _context.Assets.AddAsync(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task<AssetEntity> UpdateAsync(AssetEntity asset)
        {
            asset.Location.SRID = SRID;
            asset.UpdatedAt = DateTime.UtcNow;
            _context.Assets.Update(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return false;

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
