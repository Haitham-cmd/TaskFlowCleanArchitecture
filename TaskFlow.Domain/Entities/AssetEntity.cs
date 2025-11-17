using NetTopologySuite.Geometries;

namespace TaskFlow.Domain.Entities
{
    public class AssetEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Point Location { get; set; } = null!; // Spatial data - Longitude, Latitude
        public string AssetType { get; set; } = string.Empty; // e.g., "Equipment", "Vehicle", "Infrastructure"
        public string Status { get; set; } = "Active"; // Active, Inactive, Maintenance, Retired
        public string? SerialNumber { get; set; }
        public decimal? Value { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public Guid? FacilityId { get; set; } // Optional reference to a facility
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
