using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories
{
    public class FacilityRepository : IFacilityRepository
    {
        private readonly AppDbContext _context;
        private const int SRID = 4326; // WGS84 - Standard GPS coordinate system

        public FacilityRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FacilityEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Facilities.FindAsync(id);
        }

        public async Task<IEnumerable<FacilityEntity>> GetAllAsync()
        {
            return await _context.Facilities.ToListAsync();
        }

        public async Task<IEnumerable<FacilityEntity>> GetByTypeAsync(string facilityType)
        {
            return await _context.Facilities
                .Where(f => f.FacilityType == facilityType)
                .ToListAsync();
        }

        public async Task<IEnumerable<FacilityEntity>> GetNearbyAsync(double longitude, double latitude, double radiusInMeters)
        {
            var point = new Point(longitude, latitude) { SRID = SRID };

            return await _context.Facilities
                .Where(f => f.Location.Distance(point) <= radiusInMeters)
                .OrderBy(f => f.Location.Distance(point))
                .ToListAsync();
        }

        public async Task<IEnumerable<FacilityEntity>> GetActiveAsync()
        {
            return await _context.Facilities
                .Where(f => f.IsActive)
                .ToListAsync();
        }

        public async Task<FacilityEntity> AddAsync(FacilityEntity facility)
        {
            facility.Location.SRID = SRID;
            if (facility.ServiceArea != null)
            {
                facility.ServiceArea.SRID = SRID;
            }
            await _context.Facilities.AddAsync(facility);
            await _context.SaveChangesAsync();
            return facility;
        }

        public async Task<FacilityEntity> UpdateAsync(FacilityEntity facility)
        {
            facility.Location.SRID = SRID;
            if (facility.ServiceArea != null)
            {
                facility.ServiceArea.SRID = SRID;
            }
            facility.UpdatedAt = DateTime.UtcNow;
            _context.Facilities.Update(facility);
            await _context.SaveChangesAsync();
            return facility;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var facility = await _context.Facilities.FindAsync(id);
            if (facility == null) return false;

            _context.Facilities.Remove(facility);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
