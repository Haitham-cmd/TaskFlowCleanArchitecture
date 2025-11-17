// API Base URL - change this to your backend URL
const API_BASE_URL = window.location.origin;

// Global variables
let view;
let locationsLayer;
let facilitiesLayer;
let assetsLayer;

// Initialize the application
require([
    "esri/Map",
    "esri/views/MapView",
    "esri/Graphic",
    "esri/layers/GraphicsLayer",
    "esri/geometry/Point",
    "esri/symbols/SimpleMarkerSymbol",
    "esri/symbols/SimpleLineSymbol",
    "esri/symbols/SimpleFillSymbol",
    "esri/PopupTemplate"
], function(Map, MapView, Graphic, GraphicsLayer, Point, SimpleMarkerSymbol, SimpleLineSymbol, SimpleFillSymbol, PopupTemplate) {

    // Create graphics layers
    locationsLayer = new GraphicsLayer({ title: "Locations" });
    facilitiesLayer = new GraphicsLayer({ title: "Facilities" });
    assetsLayer = new GraphicsLayer({ title: "Assets" });

    // Create the map
    const map = new Map({
        basemap: "streets-vector",
        layers: [locationsLayer, facilitiesLayer, assetsLayer]
    });

    // Create the map view
    view = new MapView({
        container: "viewDiv",
        map: map,
        center: [-98.5795, 39.8283], // Center of USA
        zoom: 4
    });

    // Add click handler to add points by clicking on the map
    view.on("click", function(event) {
        const lat = event.mapPoint.latitude.toFixed(6);
        const lon = event.mapPoint.longitude.toFixed(6);

        // Optionally pre-fill forms with clicked coordinates
        const activeModal = document.querySelector('.modal[style*="block"]');
        if (activeModal) {
            const form = activeModal.querySelector('form');
            if (form) {
                const lonInput = form.querySelector('input[name="longitude"]');
                const latInput = form.querySelector('input[name="latitude"]');
                if (lonInput && latInput) {
                    lonInput.value = lon;
                    latInput.value = lat;
                }
            }
        }
    });

    // Load all data when map loads
    view.when(function() {
        loadAllData();
    });

    // Layer visibility toggle handlers
    document.getElementById('showLocations').addEventListener('change', function(e) {
        locationsLayer.visible = e.target.checked;
    });

    document.getElementById('showFacilities').addEventListener('change', function(e) {
        facilitiesLayer.visible = e.target.checked;
    });

    document.getElementById('showAssets').addEventListener('change', function(e) {
        assetsLayer.visible = e.target.checked;
    });
});

// Load all data from API
async function loadAllData() {
    await Promise.all([
        loadLocations(),
        loadFacilities(),
        loadAssets()
    ]);
    updateStatistics();
}

// Load locations from API
async function loadLocations() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/Locations`);
        const locations = await response.json();

        require([
            "esri/Graphic",
            "esri/geometry/Point",
            "esri/symbols/SimpleMarkerSymbol",
            "esri/PopupTemplate"
        ], function(Graphic, Point, SimpleMarkerSymbol, PopupTemplate) {
            locationsLayer.removeAll();

            locations.forEach(location => {
                const point = new Point({
                    longitude: location.location.coordinates[0],
                    latitude: location.location.coordinates[1]
                });

                const symbol = new SimpleMarkerSymbol({
                    color: [76, 175, 80],
                    size: "12px",
                    outline: {
                        color: [255, 255, 255],
                        width: 2
                    }
                });

                const popupTemplate = new PopupTemplate({
                    title: "{name}",
                    content: `
                        <b>Description:</b> {description}<br>
                        <b>Address:</b> {address}<br>
                        <b>City:</b> {city}, {state}<br>
                        <b>Country:</b> {country}<br>
                        <button onclick="deleteLocation('${location.id}')">Delete</button>
                    `
                });

                const graphic = new Graphic({
                    geometry: point,
                    symbol: symbol,
                    attributes: location,
                    popupTemplate: popupTemplate
                });

                locationsLayer.add(graphic);
            });
        });
    } catch (error) {
        console.error('Error loading locations:', error);
    }
}

// Load facilities from API
async function loadFacilities() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/Facilities`);
        const facilities = await response.json();

        require([
            "esri/Graphic",
            "esri/geometry/Point",
            "esri/symbols/SimpleMarkerSymbol",
            "esri/PopupTemplate"
        ], function(Graphic, Point, SimpleMarkerSymbol, PopupTemplate) {
            facilitiesLayer.removeAll();

            facilities.forEach(facility => {
                const point = new Point({
                    longitude: facility.location.coordinates[0],
                    latitude: facility.location.coordinates[1]
                });

                const symbol = new SimpleMarkerSymbol({
                    color: [33, 150, 243],
                    size: "14px",
                    style: "square",
                    outline: {
                        color: [255, 255, 255],
                        width: 2
                    }
                });

                const popupTemplate = new PopupTemplate({
                    title: "{name}",
                    content: `
                        <b>Type:</b> {facilityType}<br>
                        <b>Description:</b> {description}<br>
                        <b>Address:</b> {address}<br>
                        <b>Capacity:</b> {capacity}<br>
                        <b>Status:</b> ${facility.isActive ? 'Active' : 'Inactive'}<br>
                        <b>Contact:</b> {contactPerson}<br>
                        <b>Phone:</b> {contactPhone}<br>
                        <b>Email:</b> {contactEmail}<br>
                        <button onclick="deleteFacility('${facility.id}')">Delete</button>
                    `
                });

                const graphic = new Graphic({
                    geometry: point,
                    symbol: symbol,
                    attributes: facility,
                    popupTemplate: popupTemplate
                });

                facilitiesLayer.add(graphic);
            });
        });
    } catch (error) {
        console.error('Error loading facilities:', error);
    }
}

// Load assets from API
async function loadAssets() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/Assets`);
        const assets = await response.json();

        require([
            "esri/Graphic",
            "esri/geometry/Point",
            "esri/symbols/SimpleMarkerSymbol",
            "esri/PopupTemplate"
        ], function(Graphic, Point, SimpleMarkerSymbol, PopupTemplate) {
            assetsLayer.removeAll();

            assets.forEach(asset => {
                const point = new Point({
                    longitude: asset.location.coordinates[0],
                    latitude: asset.location.coordinates[1]
                });

                const symbol = new SimpleMarkerSymbol({
                    color: [255, 152, 0],
                    size: "10px",
                    style: "diamond",
                    outline: {
                        color: [255, 255, 255],
                        width: 2
                    }
                });

                const popupTemplate = new PopupTemplate({
                    title: "{name}",
                    content: `
                        <b>Type:</b> {assetType}<br>
                        <b>Description:</b> {description}<br>
                        <b>Status:</b> {status}<br>
                        <b>Serial Number:</b> {serialNumber}<br>
                        <b>Value:</b> ${asset.value ? '$' + asset.value : 'N/A'}<br>
                        <button onclick="deleteAsset('${asset.id}')">Delete</button>
                    `
                });

                const graphic = new Graphic({
                    geometry: point,
                    symbol: symbol,
                    attributes: asset,
                    popupTemplate: popupTemplate
                });

                assetsLayer.add(graphic);
            });
        });
    } catch (error) {
        console.error('Error loading assets:', error);
    }
}

// Update statistics
function updateStatistics() {
    document.getElementById('locationCount').textContent = locationsLayer.graphics.length;
    document.getElementById('facilityCount').textContent = facilitiesLayer.graphics.length;
    document.getElementById('assetCount').textContent = assetsLayer.graphics.length;
}

// Modal functions
function showAddLocationModal() {
    document.getElementById('locationModal').style.display = 'block';
}

function showAddFacilityModal() {
    document.getElementById('facilityModal').style.display = 'block';
}

function showAddAssetModal() {
    document.getElementById('assetModal').style.display = 'block';
}

function closeModal(modalId) {
    document.getElementById(modalId).style.display = 'none';
}

// Close modal when clicking outside
window.onclick = function(event) {
    if (event.target.classList.contains('modal')) {
        event.target.style.display = 'none';
    }
}

// Form submission handlers
document.getElementById('locationForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    const formData = new FormData(e.target);

    const locationData = {
        name: formData.get('name'),
        description: formData.get('description'),
        longitude: parseFloat(formData.get('longitude')),
        latitude: parseFloat(formData.get('latitude')),
        address: formData.get('address'),
        city: formData.get('city'),
        state: formData.get('state'),
        country: formData.get('country'),
        postalCode: formData.get('postalCode')
    };

    try {
        const response = await fetch(`${API_BASE_URL}/api/Locations`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(locationData)
        });

        if (response.ok) {
            closeModal('locationModal');
            e.target.reset();
            await loadLocations();
            updateStatistics();
            alert('Location added successfully!');
        } else {
            alert('Error adding location');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error adding location');
    }
});

document.getElementById('facilityForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    const formData = new FormData(e.target);

    const facilityData = {
        name: formData.get('name'),
        description: formData.get('description'),
        longitude: parseFloat(formData.get('longitude')),
        latitude: parseFloat(formData.get('latitude')),
        facilityType: formData.get('facilityType'),
        address: formData.get('address'),
        capacity: formData.get('capacity') ? parseInt(formData.get('capacity')) : null,
        isActive: formData.get('isActive') === 'on',
        contactPerson: formData.get('contactPerson'),
        contactPhone: formData.get('contactPhone'),
        contactEmail: formData.get('contactEmail')
    };

    try {
        const response = await fetch(`${API_BASE_URL}/api/Facilities`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(facilityData)
        });

        if (response.ok) {
            closeModal('facilityModal');
            e.target.reset();
            await loadFacilities();
            updateStatistics();
            alert('Facility added successfully!');
        } else {
            alert('Error adding facility');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error adding facility');
    }
});

document.getElementById('assetForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    const formData = new FormData(e.target);

    const assetData = {
        name: formData.get('name'),
        description: formData.get('description'),
        longitude: parseFloat(formData.get('longitude')),
        latitude: parseFloat(formData.get('latitude')),
        assetType: formData.get('assetType'),
        status: formData.get('status'),
        serialNumber: formData.get('serialNumber'),
        value: formData.get('value') ? parseFloat(formData.get('value')) : null
    };

    try {
        const response = await fetch(`${API_BASE_URL}/api/Assets`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(assetData)
        });

        if (response.ok) {
            closeModal('assetModal');
            e.target.reset();
            await loadAssets();
            updateStatistics();
            alert('Asset added successfully!');
        } else {
            alert('Error adding asset');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error adding asset');
    }
});

// Delete functions
async function deleteLocation(id) {
    if (confirm('Are you sure you want to delete this location?')) {
        try {
            const response = await fetch(`${API_BASE_URL}/api/Locations/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                await loadLocations();
                updateStatistics();
                view.popup.close();
                alert('Location deleted successfully!');
            } else {
                alert('Error deleting location');
            }
        } catch (error) {
            console.error('Error:', error);
            alert('Error deleting location');
        }
    }
}

async function deleteFacility(id) {
    if (confirm('Are you sure you want to delete this facility?')) {
        try {
            const response = await fetch(`${API_BASE_URL}/api/Facilities/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                await loadFacilities();
                updateStatistics();
                view.popup.close();
                alert('Facility deleted successfully!');
            } else {
                alert('Error deleting facility');
            }
        } catch (error) {
            console.error('Error:', error);
            alert('Error deleting facility');
        }
    }
}

async function deleteAsset(id) {
    if (confirm('Are you sure you want to delete this asset?')) {
        try {
            const response = await fetch(`${API_BASE_URL}/api/Assets/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                await loadAssets();
                updateStatistics();
                view.popup.close();
                alert('Asset deleted successfully!');
            } else {
                alert('Error deleting asset');
            }
        } catch (error) {
            console.error('Error:', error);
            alert('Error deleting asset');
        }
    }
}

// Search nearby functionality
async function searchNearby() {
    const radius = document.getElementById('searchRadius').value || 5000;

    if (!view.center) {
        alert('Please wait for the map to load');
        return;
    }

    const lon = view.center.longitude;
    const lat = view.center.latitude;

    try {
        // Search for nearby locations, facilities, and assets
        const [locationsRes, facilitiesRes, assetsRes] = await Promise.all([
            fetch(`${API_BASE_URL}/api/Locations/nearby?longitude=${lon}&latitude=${lat}&radiusInMeters=${radius}`),
            fetch(`${API_BASE_URL}/api/Facilities/nearby?longitude=${lon}&latitude=${lat}&radiusInMeters=${radius}`),
            fetch(`${API_BASE_URL}/api/Assets/nearby?longitude=${lon}&latitude=${lat}&radiusInMeters=${radius}`)
        ]);

        const locations = await locationsRes.json();
        const facilities = await facilitiesRes.json();
        const assets = await assetsRes.json();

        alert(`Found nearby:\n${locations.length} Locations\n${facilities.length} Facilities\n${assets.length} Assets`);
    } catch (error) {
        console.error('Error searching nearby:', error);
        alert('Error searching nearby items');
    }
}
