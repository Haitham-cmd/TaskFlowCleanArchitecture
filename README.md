# TaskFlow GIS Application

A comprehensive 3-tier GIS application built with .NET 9.0 and Esri ArcGIS JavaScript SDK.

## Architecture

This application follows Clean Architecture principles with clear separation of concerns:

### 1. **API Layer** (TaskFlow.Api)
- ASP.NET Core Web API
- REST endpoints for Locations, Facilities, and Assets
- CORS enabled for frontend communication
- Serves static files for the web UI

### 2. **Application Layer** (TaskFlow.Application)
- Business logic using CQRS pattern with MediatR
- Commands for Create, Update, Delete operations
- Queries for Read operations
- DTOs for data transfer

### 3. **Domain Layer** (TaskFlow.Domain)
- Domain entities with spatial properties
- Repository interfaces
- Business rules and validations

### 4. **Infrastructure Layer** (TaskFlow.Infrastructure)
- Entity Framework Core for data access
- NetTopologySuite for spatial data support
- SQL Server with spatial data types
- Repository implementations with spatial queries

### 5. **Frontend (UI Layer)**
- HTML5, CSS3, and JavaScript
- Esri ArcGIS JavaScript SDK 4.28
- Interactive map with CRUD operations
- Responsive design

## Features

### GIS Entities

1. **Locations**
   - Name, description, address details
   - Spatial point data (longitude/latitude)
   - Nearby search capability

2. **Facilities**
   - Different facility types (Office, Warehouse, Store, Factory)
   - Capacity and active status
   - Contact information
   - Optional service area polygons
   - Spatial queries for nearby facilities

3. **Assets**
   - Asset types (Equipment, Vehicle, Infrastructure, Tools)
   - Status tracking (Active, Inactive, Maintenance, Retired)
   - Value and maintenance tracking
   - Association with facilities

### Map Features

- **Interactive Map**: ArcGIS basemap with multiple layers
- **Layer Control**: Toggle visibility for Locations, Facilities, and Assets
- **Add Features**: Click to add new features or use forms
- **Popup Information**: Click on map features to view details
- **Delete**: Remove features directly from popups
- **Nearby Search**: Find features within a specified radius
- **Statistics**: Real-time count of features

## Setup Instructions

### Prerequisites

- .NET 9.0 SDK
- SQL Server (local or remote)
- Visual Studio 2022 or VS Code

### Database Setup

1. **Update Connection String** (if needed)

   Edit `TaskFlow.Infrastructure/DependencyInjection.cs`:
   ```csharp
   option.UseSqlServer("Data Source=.;Initial Catalog=TaskFlowDB;User ID=sa;Password=123456789;Encrypt=False;Trust Server Certificate=True",
       sqlServerOptions => sqlServerOptions.UseNetTopologySuite());
   ```

2. **Create Database Migration**

   ```bash
   cd /home/user/TaskFlowCleanArchitecture
   dotnet ef migrations add AddGISEntities --project TaskFlow.Infrastructure --startup-project TaskFlow.Api
   ```

3. **Update Database**

   ```bash
   dotnet ef database update --project TaskFlow.Infrastructure --startup-project TaskFlow.Api
   ```

### Run the Application

1. **Build the Solution**

   ```bash
   dotnet build
   ```

2. **Run the API**

   ```bash
   cd TaskFlow.Api
   dotnet run
   ```

3. **Access the Application**

   Open your browser and navigate to:
   - Frontend UI: `https://localhost:5001` or `http://localhost:5000`
   - API Documentation (Scalar): `https://localhost:5001/scalar/v1`
   - OpenAPI: `https://localhost:5001/openapi/v1.json`

## API Endpoints

### Locations

- `GET /api/Locations` - Get all locations
- `GET /api/Locations/{id}` - Get location by ID
- `GET /api/Locations/nearby?longitude={lon}&latitude={lat}&radiusInMeters={radius}` - Get nearby locations
- `POST /api/Locations` - Create new location
- `PUT /api/Locations/{id}` - Update location
- `DELETE /api/Locations/{id}` - Delete location

### Facilities

- `GET /api/Facilities` - Get all facilities
- `GET /api/Facilities/active` - Get active facilities
- `GET /api/Facilities/{id}` - Get facility by ID
- `GET /api/Facilities/nearby?longitude={lon}&latitude={lat}&radiusInMeters={radius}` - Get nearby facilities
- `POST /api/Facilities` - Create new facility
- `PUT /api/Facilities/{id}` - Update facility
- `DELETE /api/Facilities/{id}` - Delete facility

### Assets

- `GET /api/Assets` - Get all assets
- `GET /api/Assets/{id}` - Get asset by ID
- `GET /api/Assets/nearby?longitude={lon}&latitude={lat}&radiusInMeters={radius}` - Get nearby assets
- `POST /api/Assets` - Create new asset
- `PUT /api/Assets/{id}` - Update asset
- `DELETE /api/Assets/{id}` - Delete asset

## Technology Stack

### Backend
- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core 9.0** - ORM with spatial support
- **NetTopologySuite** - Spatial data library
- **MediatR** - CQRS pattern implementation
- **SQL Server** - Database with spatial data types

### Frontend
- **HTML5/CSS3** - Modern web standards
- **JavaScript (ES6+)** - Client-side logic
- **Esri ArcGIS API for JavaScript 4.28** - GIS mapping and visualization
- **Responsive Design** - Works on desktop and mobile

## Project Structure

```
TaskFlowCleanArchitecture/
├── TaskFlow.Api/
│   ├── Controllers/
│   │   ├── EmployeesController.cs
│   │   ├── LocationsController.cs
│   │   ├── FacilitiesController.cs
│   │   └── AssetsController.cs
│   ├── wwwroot/
│   │   ├── index.html
│   │   ├── css/
│   │   │   └── styles.css
│   │   └── js/
│   │       └── app.js
│   └── Program.cs
├── TaskFlow.Application/
│   ├── Commands/
│   │   ├── Location/
│   │   ├── Facility/
│   │   └── Asset/
│   ├── Queries/
│   │   ├── Location/
│   │   ├── Facility/
│   │   └── Asset/
│   └── DTOs/
├── TaskFlow.Domain/
│   ├── Entities/
│   │   ├── LocationEntity.cs
│   │   ├── FacilityEntity.cs
│   │   └── AssetEntity.cs
│   └── Interfaces/
│       ├── ILocationRepository.cs
│       ├── IFacilityRepository.cs
│       └── IAssetRepository.cs
└── TaskFlow.Infrastructure/
    ├── Data/
    │   └── AppDbContext.cs
    ├── Repositories/
    │   ├── LocationRepository.cs
    │   ├── FacilityRepository.cs
    │   └── AssetRepository.cs
    └── Migrations/
```

## Key Features Implementation

### Spatial Data Support

The application uses NetTopologySuite to handle spatial data:

- **Point geometries** for all entity locations
- **Polygon geometries** for facility service areas
- **Spatial indexes** for efficient queries
- **Distance calculations** for nearby searches
- **SRID 4326** (WGS84) for GPS coordinates

### CQRS Pattern

Commands and Queries are separated:

- **Commands**: AddCommand, UpdateCommand, DeleteCommand
- **Queries**: GetByIdQuery, GetAllQuery, GetNearbyQuery
- **Handlers**: MediatR handlers for each command/query

### Repository Pattern

Clean separation between domain and data access:

- Generic repository interfaces in Domain layer
- Concrete implementations in Infrastructure layer
- Spatial query support for geographic operations

## Usage Examples

### Adding a Location via API

```bash
curl -X POST https://localhost:5001/api/Locations \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Office HQ",
    "description": "Main headquarters",
    "longitude": -122.4194,
    "latitude": 37.7749,
    "address": "123 Main St",
    "city": "San Francisco",
    "state": "CA",
    "country": "USA",
    "postalCode": "94102"
  }'
```

### Searching Nearby Facilities

```bash
curl "https://localhost:5001/api/Facilities/nearby?longitude=-122.4194&latitude=37.7749&radiusInMeters=5000"
```

## Frontend Usage

1. **View Map**: The map loads automatically with all features
2. **Toggle Layers**: Use the sidebar checkboxes to show/hide layers
3. **Add Features**: Click the "Add Location/Facility/Asset" buttons
4. **Fill Form**: Enter details in the modal form
5. **Click Map**: Optionally click the map to set coordinates
6. **Save**: Submit the form to add the feature
7. **View Details**: Click any map feature to see its popup
8. **Delete**: Use the delete button in the popup to remove features
9. **Search Nearby**: Set a radius and click "Search" to find nearby features

## Spatial Queries

The application supports various spatial queries:

- **Distance-based search**: Find features within a radius
- **Bounding box queries**: Get features in a geographic area
- **Nearest neighbor**: Find closest features
- **Spatial indexing**: Fast queries on large datasets

## Future Enhancements

- User authentication and authorization
- Real-time updates with SignalR
- Offline support with service workers
- Advanced spatial analysis (buffer zones, intersections)
- Route planning and navigation
- Data export (GeoJSON, KML, Shapefile)
- Clustering for large datasets
- Heatmaps for asset density visualization

## Troubleshooting

### Database Connection Issues

If you encounter database connection errors:
1. Verify SQL Server is running
2. Check connection string in `DependencyInjection.cs`
3. Ensure SQL Server supports spatial data types

### Spatial Data Errors

If spatial queries fail:
1. Ensure NetTopologySuite packages are installed
2. Verify `.UseNetTopologySuite()` is called in DbContext configuration
3. Check that SRID is set correctly (4326 for GPS coordinates)

### Frontend Not Loading

If the frontend doesn't appear:
1. Ensure `app.UseStaticFiles()` and `app.UseDefaultFiles()` are in `Program.cs`
2. Check that wwwroot folder contains index.html
3. Verify CORS is enabled in Program.cs

## License

This project is provided as-is for educational and development purposes.

## Support

For issues or questions:
- Check the troubleshooting section
- Review the API documentation at `/scalar/v1`
- Examine the browser console for frontend errors
- Check the application logs for backend errors
