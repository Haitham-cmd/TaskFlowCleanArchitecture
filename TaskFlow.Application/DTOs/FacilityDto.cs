namespace TaskFlow.Application.DTOs
{
    public class FacilityDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string FacilityType { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int? Capacity { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ContactPerson { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
    }
}
