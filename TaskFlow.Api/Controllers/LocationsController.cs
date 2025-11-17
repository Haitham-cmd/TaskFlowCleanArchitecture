using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;
using TaskFlow.Application.Commands.Location;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Queries.Location;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController(ISender sender) : ControllerBase
    {
        private const int SRID = 4326;

        [HttpPost("")]
        public async Task<IActionResult> AddLocationAsync([FromBody] LocationDto locationDto)
        {
            var location = new LocationEntity
            {
                Id = locationDto.Id ?? Guid.NewGuid(),
                Name = locationDto.Name,
                Description = locationDto.Description,
                Location = new Point(locationDto.Longitude, locationDto.Latitude) { SRID = SRID },
                Address = locationDto.Address,
                City = locationDto.City,
                State = locationDto.State,
                Country = locationDto.Country,
                PostalCode = locationDto.PostalCode
            };

            var result = await sender.Send(new AddLocationCommand(location));
            return Ok(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllLocationsAsync()
        {
            var result = await sender.Send(new GetAllLocationsQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLocationByIdAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new GetLocationByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyLocationsAsync(
            [FromQuery] double longitude,
            [FromQuery] double latitude,
            [FromQuery] double radiusInMeters = 5000)
        {
            var result = await sender.Send(new GetNearbyLocationsQuery(longitude, latitude, radiusInMeters));
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLocationAsync([FromRoute] Guid id, [FromBody] LocationDto locationDto)
        {
            var location = new LocationEntity
            {
                Id = id,
                Name = locationDto.Name,
                Description = locationDto.Description,
                Location = new Point(locationDto.Longitude, locationDto.Latitude) { SRID = SRID },
                Address = locationDto.Address,
                City = locationDto.City,
                State = locationDto.State,
                Country = locationDto.Country,
                PostalCode = locationDto.PostalCode
            };

            var result = await sender.Send(new UpdateLocationCommand(location));
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocationAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new DeleteLocationCommand(id));
            if (!result)
                return NotFound();
            return Ok(new { message = "Location deleted successfully" });
        }
    }
}
