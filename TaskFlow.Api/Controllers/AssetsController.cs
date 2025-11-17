using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;
using TaskFlow.Application.Commands.Asset;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Queries.Asset;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController(ISender sender) : ControllerBase
    {
        private const int SRID = 4326;

        [HttpPost("")]
        public async Task<IActionResult> AddAssetAsync([FromBody] AssetDto assetDto)
        {
            var asset = new AssetEntity
            {
                Id = assetDto.Id ?? Guid.NewGuid(),
                Name = assetDto.Name,
                Description = assetDto.Description,
                Location = new Point(assetDto.Longitude, assetDto.Latitude) { SRID = SRID },
                AssetType = assetDto.AssetType,
                Status = assetDto.Status,
                SerialNumber = assetDto.SerialNumber,
                Value = assetDto.Value,
                PurchaseDate = assetDto.PurchaseDate,
                LastMaintenanceDate = assetDto.LastMaintenanceDate,
                NextMaintenanceDate = assetDto.NextMaintenanceDate,
                FacilityId = assetDto.FacilityId
            };

            var result = await sender.Send(new AddAssetCommand(asset));
            return Ok(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllAssetsAsync()
        {
            var result = await sender.Send(new GetAllAssetsQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssetByIdAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new GetAssetByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyAssetsAsync(
            [FromQuery] double longitude,
            [FromQuery] double latitude,
            [FromQuery] double radiusInMeters = 5000)
        {
            var result = await sender.Send(new GetNearbyAssetsQuery(longitude, latitude, radiusInMeters));
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAssetAsync([FromRoute] Guid id, [FromBody] AssetDto assetDto)
        {
            var asset = new AssetEntity
            {
                Id = id,
                Name = assetDto.Name,
                Description = assetDto.Description,
                Location = new Point(assetDto.Longitude, assetDto.Latitude) { SRID = SRID },
                AssetType = assetDto.AssetType,
                Status = assetDto.Status,
                SerialNumber = assetDto.SerialNumber,
                Value = assetDto.Value,
                PurchaseDate = assetDto.PurchaseDate,
                LastMaintenanceDate = assetDto.LastMaintenanceDate,
                NextMaintenanceDate = assetDto.NextMaintenanceDate,
                FacilityId = assetDto.FacilityId
            };

            var result = await sender.Send(new UpdateAssetCommand(asset));
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAssetAsync([FromRoute] Guid id)
        {
            var result = await sender.Send(new DeleteAssetCommand(id));
            if (!result)
                return NotFound();
            return Ok(new { message = "Asset deleted successfully" });
        }
    }
}
