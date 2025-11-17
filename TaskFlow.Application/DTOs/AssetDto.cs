namespace TaskFlow.Application.DTOs
{
    public class AssetDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string AssetType { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public string? SerialNumber { get; set; }
        public decimal? Value { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public Guid? FacilityId { get; set; }
    }
}
