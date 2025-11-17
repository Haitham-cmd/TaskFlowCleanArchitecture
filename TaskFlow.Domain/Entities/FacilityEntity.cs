using NetTopologySuite.Geometries;

namespace TaskFlow.Domain.Entities
{
    public class FacilityEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Point Location { get; set; } = null!; // Spatial data - Longitude, Latitude
        public string FacilityType { get; set; } = string.Empty; // e.g., "Office", "Warehouse", "Store", "Factory"
        public string? Address { get; set; }
        public int? Capacity { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ContactPerson { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public Polygon? ServiceArea { get; set; } // Optional polygon representing the service area
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
