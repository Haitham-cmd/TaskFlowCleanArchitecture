# Quick Setup Guide

## Step-by-Step Instructions

### 1. Install Prerequisites

Ensure you have:
- .NET 9.0 SDK installed
- SQL Server (Express or higher)
- A code editor (Visual Studio 2022, VS Code, or Rider)

### 2. Clone and Restore

```bash
cd TaskFlowCleanArchitecture
dotnet restore
```

### 3. Configure Database

Open `TaskFlow.Infrastructure/DependencyInjection.cs` and update the connection string if needed:

```csharp
option.UseSqlServer("Data Source=.;Initial Catalog=TaskFlowDB;User ID=sa;Password=YOUR_PASSWORD;Encrypt=False;Trust Server Certificate=True",
    sqlServerOptions => sqlServerOptions.UseNetTopologySuite());
```

### 4. Create and Apply Migrations

```bash
# Add migration
dotnet ef migrations add InitialCreate --project TaskFlow.Infrastructure --startup-project TaskFlow.Api

# Update database
dotnet ef database update --project TaskFlow.Infrastructure --startup-project TaskFlow.Api
```

If you don't have dotnet-ef tool installed:
```bash
dotnet tool install --global dotnet-ef
```

### 5. Build the Solution

```bash
dotnet build
```

### 6. Run the Application

```bash
cd TaskFlow.Api
dotnet run
```

Or use Visual Studio:
1. Open `TaskFlow.sln`
2. Set `TaskFlow.Api` as the startup project
3. Press F5 to run

### 7. Access the Application

Once running, open your browser:

- **Frontend Application**: https://localhost:5001 or http://localhost:5000
- **API Documentation (Scalar)**: https://localhost:5001/scalar/v1
- **OpenAPI Spec**: https://localhost:5001/openapi/v1.json

## Testing the Application

### Test the API with curl

```bash
# Add a location
curl -X POST https://localhost:5001/api/Locations \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "name": "Test Location",
    "description": "A test location",
    "longitude": -122.4194,
    "latitude": 37.7749,
    "address": "123 Test St",
    "city": "San Francisco",
    "state": "CA",
    "country": "USA"
  }'

# Get all locations
curl -k https://localhost:5001/api/Locations

# Search nearby
curl -k "https://localhost:5001/api/Locations/nearby?longitude=-122.4194&latitude=37.7749&radiusInMeters=10000"
```

### Test the Frontend

1. Open https://localhost:5001 in your browser
2. You should see a map with the TaskFlow header
3. Click "Add Location" to add a new location
4. Fill in the form and submit
5. The location should appear on the map
6. Click on the location marker to see details

## Database Schema

The application creates three main spatial tables:

### Locations
- Id (uniqueidentifier)
- Name (nvarchar(200))
- Description (nvarchar)
- Location (geography - Point)
- Address, City, State, Country, PostalCode
- CreatedAt, UpdatedAt (datetime2)

### Facilities
- Id (uniqueidentifier)
- Name (nvarchar(200))
- Description (nvarchar)
- Location (geography - Point)
- FacilityType (nvarchar(100))
- Capacity (int)
- IsActive (bit)
- ContactPerson, ContactPhone, ContactEmail
- ServiceArea (geography - Polygon, nullable)
- CreatedAt, UpdatedAt (datetime2)

### Assets
- Id (uniqueidentifier)
- Name (nvarchar(200))
- Description (nvarchar)
- Location (geography - Point)
- AssetType (nvarchar(100))
- Status (nvarchar(50))
- SerialNumber (nvarchar)
- Value (decimal(18,2))
- PurchaseDate, LastMaintenanceDate, NextMaintenanceDate (datetime2)
- FacilityId (uniqueidentifier, nullable)
- CreatedAt, UpdatedAt (datetime2)

## Sample Data

You can add sample data through the API or frontend:

### Sample Locations

```json
{
  "name": "Golden Gate Park",
  "description": "Large urban park",
  "longitude": -122.4862,
  "latitude": 37.7694,
  "city": "San Francisco",
  "state": "CA",
  "country": "USA"
}
```

### Sample Facility

```json
{
  "name": "Downtown Warehouse",
  "description": "Main storage facility",
  "longitude": -122.4194,
  "latitude": 37.7749,
  "facilityType": "Warehouse",
  "capacity": 5000,
  "isActive": true,
  "contactPerson": "John Doe",
  "contactPhone": "555-0100",
  "contactEmail": "john.doe@example.com"
}
```

### Sample Asset

```json
{
  "name": "Delivery Truck #1",
  "description": "Primary delivery vehicle",
  "longitude": -122.4194,
  "latitude": 37.7749,
  "assetType": "Vehicle",
  "status": "Active",
  "serialNumber": "VEH-001",
  "value": 45000.00
}
```

## Troubleshooting

### Issue: Cannot connect to database

**Solution**:
1. Ensure SQL Server is running
2. Check connection string in `DependencyInjection.cs`
3. Verify user credentials have permission to create databases

### Issue: Migration fails

**Solution**:
1. Install dotnet-ef tool: `dotnet tool install --global dotnet-ef`
2. Clean the solution: `dotnet clean`
3. Rebuild: `dotnet build`
4. Try migration again

### Issue: Frontend shows blank page

**Solution**:
1. Check browser console for errors
2. Ensure API is running
3. Verify CORS is enabled in Program.cs
4. Check that wwwroot folder contains index.html

### Issue: Spatial queries fail

**Solution**:
1. Verify NetTopologySuite packages are installed
2. Check that `.UseNetTopologySuite()` is in the connection string configuration
3. Ensure spatial indexes are created (happens automatically with migration)

### Issue: Map doesn't load

**Solution**:
1. Check internet connection (ArcGIS SDK loads from CDN)
2. Check browser console for JavaScript errors
3. Verify API_BASE_URL in app.js matches your backend URL

## Development Tips

### Adding New Entities

1. Create entity in `TaskFlow.Domain/Entities`
2. Add repository interface in `TaskFlow.Domain/Interfaces`
3. Implement repository in `TaskFlow.Infrastructure/Repositories`
4. Register in `DependencyInjection.cs`
5. Add DbSet in `AppDbContext.cs`
6. Create commands/queries in `TaskFlow.Application`
7. Create controller in `TaskFlow.Api/Controllers`
8. Add migration and update database

### Modifying Map Symbols

Edit `wwwroot/js/app.js` and modify the SimpleMarkerSymbol properties:

```javascript
const symbol = new SimpleMarkerSymbol({
    color: [255, 0, 0],  // RGB color
    size: "12px",        // Size
    style: "circle",     // circle, square, diamond, etc.
    outline: {
        color: [255, 255, 255],
        width: 2
    }
});
```

### Changing Basemap

In `app.js`, modify the Map creation:

```javascript
const map = new Map({
    basemap: "satellite",  // Try: streets, satellite, hybrid, topo, gray, dark-gray, oceans, national-geographic, terrain
    layers: [locationsLayer, facilitiesLayer, assetsLayer]
});
```

## Next Steps

1. Add authentication and authorization
2. Implement user roles and permissions
3. Add data validation
4. Implement logging
5. Add unit tests
6. Add integration tests
7. Set up CI/CD pipeline
8. Deploy to cloud (Azure, AWS, etc.)

## Additional Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [ArcGIS API for JavaScript](https://developers.arcgis.com/javascript)
- [NetTopologySuite](https://github.com/NetTopologySuite/NetTopologySuite)
- [MediatR](https://github.com/jbogard/MediatR)
