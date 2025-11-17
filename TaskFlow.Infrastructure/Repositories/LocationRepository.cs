using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _context;
        private const int SRID = 4326; // WGS84 - Standard GPS coordinate system

        public LocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LocationEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Locations.FindAsync(id);
        }

        public async Task<IEnumerable<LocationEntity>> GetAllAsync()
        {
            return await _context.Locations.ToListAsync();
        }

        public async Task<IEnumerable<LocationEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters)
        {
            var point = new Point(longitude, latitude) { SRID = SRID };

            return await _context.Locations
                .Where(l => l.Location.Distance(point) <= radiusInMeters)
                .OrderBy(l => l.Location.Distance(point))
                .ToListAsync();
        }

        public async Task<LocationEntity> AddAsync(LocationEntity location)
        {
            location.Location.SRID = SRID;
            await _context.Locations.AddAsync(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<LocationEntity> UpdateAsync(LocationEntity location)
        {
            location.Location.SRID = SRID;
            location.UpdatedAt = DateTime.UtcNow;
            _context.Locations.Update(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null) return false;

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
