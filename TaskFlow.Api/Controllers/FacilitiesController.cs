using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;
using TaskFlow.Application.Commands.Facility;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Queries.Facility;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilitiesController(ISender sender) : ControllerBase
    {
        private const int SRID = 4326;

        [HttpPost("")]
        public async Task<IActionResult> AddFacilityAsync([FromBody] FacilityDto facilityDto)
        {
            var facility = new FacilityEntity
            {
                Id = facilityDto.Id ?? Guid.NewGuid(),
                Name = facilityDto.Name,
                Description = facilityDto.Description,
                Location = new Point(facilityDto.Longitude, facilityDto.Latitude) { SRID = SRID },
                FacilityType = facilityDto.FacilityType,
                Address = facilityDto.Address,
                Capacity = facilityDto.Capacity,
                IsActive = facilityDto.IsActive,
                ContactPerson = facilityDto.ContactPerson,
                ContactPhone = facilityDto.ContactPhone,
                ContactEmail = facilityDto.ContactEmail
            };

            var result = await sender.Send(new AddFacilityCommand(facility));
            return Ok(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllFacilitiesAsync()
        {
            var result = await sender.Send(new GetAllFacilitiesQuery());
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveFacilitiesAsync()
        {
            var result = await sender.Send(new GetActiveFacilitiesQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFacilityByIdAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new GetFacilityByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyFacilitiesAsync(
            [FromQuery] double longitude,
            [FromQuery] double latitude,
            [FromQuery] double radiusInMeters = 5000)
        {
            var result = await sender.Send(new GetNearbyFacilitiesQuery(longitude, latitude, radiusInMeters));
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFacilityAsync([FromRoute] Guid id, [FromBody] FacilityDto facilityDto)
        {
            var facility = new FacilityEntity
            {
                Id = id,
                Name = facilityDto.Name,
                Description = facilityDto.Description,
                Location = new Point(facilityDto.Longitude, facilityDto.Latitude) { SRID = SRID },
                FacilityType = facilityDto.FacilityType,
                Address = facilityDto.Address,
                Capacity = facilityDto.Capacity,
                IsActive = facilityDto.IsActive,
                ContactPerson = facilityDto.ContactPerson,
                ContactPhone = facilityDto.ContactPhone,
                ContactEmail = facilityDto.ContactEmail
            };

            var result = await sender.Send(new UpdateFacilityCommand(facility));
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacilityAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new DeleteFacilityCommand(id));
            if (!result)
                return NotFound();
            return Ok(new { message = "Facility deleted successfully" });
        }
    }
}
