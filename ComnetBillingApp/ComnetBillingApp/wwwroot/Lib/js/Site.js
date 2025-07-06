let map;
let userPin;
function loadMap() {
    console.log("map loading...");

    map = new Microsoft.Maps.Map('#myMap', {
        mapTypeId: Microsoft.Maps.MapTypeId.grayscale,
        zoom: 10,
        center: new Microsoft.Maps.Location(-6.1659, 39.2026)
    });

    Microsoft.Maps.Events.addHandler(map, 'click', function (e) {
        if (e.targetType === 'map') {
            var point = e.location;
            var latitude = point.latitude;
            var longitude = point.longitude;

            document.getElementById('latitude').value = latitude;
            document.getElementById('longitude').value = longitude;

            if (userPin) {
                map.entities.remove(userPin);
            }

            userPin = new Microsoft.Maps.Pushpin(point, {
                title: 'site',
                color: 'red'
            });
            map.entities.push(userPin);
        }
    });

    console.log("Map initialized.");
}

function updateMapWithZoneSite(zoneSite) {
    console.log(`Updating map with zone/site: ${zoneSite}`);

    if (!map) {
        return;
    }

    let coordinates;

    switch (zoneSite) {
        case "Mainland":
            coordinates = { lat: -6.1639, lon: 39.1979 }; //  Dar es Salaam
            break;
        case "Zanzibar":
            coordinates = { lat: -6.1659, lon: 39.2024 }; // Zanzibar City
            break;
        case "Pemba":
            coordinates = { lat: -5.3221, lon: 39.8180 }; // Wete
            break;
        case "Tanga":
            coordinates = { lat: -6.7355, lon: 39.1034 };
            break;
        case "Mwanza":
            coordinates = { lat: -2.5167, lon: 32.9333 };
            break;
        case "Arusha":
            coordinates = { lat: -3.3869, lon: 36.6888 };
            break;
        case "Dar es Salaam":
            coordinates = { lat: -6.7924, lon: 39.2083 };
            break;
        case "Dodoma":
            coordinates = { lat: -6.1639, lon: 35.7516 };
            break;
        case "Kigoma":
            coordinates = { lat: -4.8934, lon: 29.6204 };
            break;
        case "Kilimanjaro":
            coordinates = { lat: -3.0674, lon: 37.3540 };
            break;
        case "Pwani":
            coordinates = { lat: -6.3210, lon: 38.1941 };
            break;
        case "Geita":
            coordinates = { lat: -2.8167, lon: 32.1667 };
            break;
        case "Iringa":
            coordinates = { lat: -7.7716, lon: 35.6895 };
            break;
        case "Kagera":
            coordinates = { lat: -1.6755, lon: 30.0661 };
            break;
        case "Katavi":
            coordinates = { lat: -6.1423, lon: 31.3035 };
            break;
        case "Lindi":
            coordinates = { lat: -10.3642, lon: 39.6887 };
            break;
        case "Manyara":
            coordinates = { lat: -4.6890, lon: 35.6364 };
            break;
        case "Mara":
            coordinates = { lat: -1.5840, lon: 34.2857 };
            break;
        case "Mbeya":
            coordinates = { lat: -8.8910, lon: 33.4810 };
            break;
        case "Morogoro":
            coordinates = { lat: -6.8275, lon: 37.6592 };
            break;
        case "Mtwara":
            coordinates = { lat: -10.3150, lon: 40.1880 };
            break;
        case "Njombe":
            coordinates = { lat: -9.2163, lon: 34.7777 };
            break;
        case "Rukwa":
            coordinates = { lat: -8.2495, lon: 31.3020 };
            break;
        case "Ruvuma":
            coordinates = { lat: -9.1575, lon: 35.1010 };
            break;
        case "Shinyanga":
            coordinates = { lat: -3.6519, lon: 33.1932 };
            break;
        case "Simiyu":
            coordinates = { lat: -3.6370, lon: 34.1440 };
            break;
        case "Singida":
            coordinates = { lat: -4.7370, lon: 34.4800 };
            break;
        case "Songwe":
            coordinates = { lat: -8.6175, lon: 32.6975 };
            break;
        case "Tabora":
            coordinates = { lat: -5.0050, lon: 32.4000 };
            break;

        // Zanzibar districts islands
        case "Zanzibar City":
            coordinates = { lat: -6.1659, lon: 39.2024 };
            break;
        case "Kaskazini A":
            coordinates = { lat: -6.2500, lon: 38.7850 }; 
            break;
        case "Kaskazini B":
            coordinates = { lat: -6.1840, lon: 38.8000 }; 
            break;
        case "Unguja South":
            coordinates = { lat: -6.2973, lon: 39.5182 }; 
            break;
        case "Mji Mkongwe":
            coordinates = { lat: -6.3467, lon: 39.4870 }; 

        // Pemba districts islands
        case "Pemba North":
            coordinates = { lat: -5.3221, lon: 39.8180 }; 
            break;
        case "Pemba South":
            coordinates = { lat: -5.3167, lon: 39.5953 }; 
            break;
        case "Pemba East":
            coordinates = { lat: -5.3512, lon: 39.5827 }; 
            break;
        case "Pemba West":
            coordinates = { lat: -5.2277, lon: 39.8501 };
            break;

        // Mainland districts
        case "Kigoma Urban":
            coordinates = { lat: -4.8934, lon: 29.6204 };
            break;
        case "Kigoma Rural":
            coordinates = { lat: -4.7500, lon: 29.6000 };
            break;
        case "Ilala":
            coordinates = { lat: -6.7870, lon: 39.2150 };
            break;
        case "Kinondoni":
            coordinates = { lat: -6.7630, lon: 39.2420 };
            break;
        case "Temeke":
            coordinates = { lat: -6.8834, lon: 39.2327 };
            break;
        case "Dodoma Urban":
            coordinates = { lat: -6.3034, lon: 35.7400 };
            break;
        case "Dodoma Rural":
            coordinates = { lat: -6.5094, lon: 35.8441 };
            break;
        case "Mwanza Urban":
            coordinates = { lat: -2.5167, lon: 32.9333 };
            break;
        case "Mwanza Rural":
            coordinates = { lat: -2.7500, lon: 32.8000 };
            break;
        case "Arusha Urban":
            coordinates = { lat: -3.3869, lon: 36.6888 };
            break;
        case "Arusha Rural":
            coordinates = { lat: -3.1780, lon: 36.7420 };
            break;
        case "Babati":
            coordinates = { lat: -4.5901, lon: 35.7400 };
            break;
        case "Hanang":
            coordinates = { lat: -4.8000, lon: 35.9000 };
            break;
        case "Kiteto":
            coordinates = { lat: -4.6490, lon: 37.1344 };
            break;
        case "Mbulu":
            coordinates = { lat: -4.2833, lon: 35.8833 };
            break;
        case "Ngorongoro":
            coordinates = { lat: -3.2200, lon: 35.5792 };
            break;
        case "Simanjiro":
            coordinates = { lat: -3.4500, lon: 36.0000 };
            break;
        case "Shinyanga Urban":
            coordinates = { lat: -3.6545, lon: 33.3071 };
            break;
        case "Shinyanga Rural":
            coordinates = { lat: -3.6820, lon: 33.4300 };
            break;
        case "Simiyu":
            coordinates = { lat: -3.5681, lon: 34.2348 };
            break;
        case "Tabora Urban":
            coordinates = { lat: -6.6295, lon: 32.8104 };
            break;
        case "Tabora Rural":
            coordinates = { lat: -6.5131, lon: 32.6000 };
            break;
        case "Mtwara Urban":
            coordinates = { lat: -10.3430, lon: 40.1860 };
            break;
        case "Mtwara Rural":
            coordinates = { lat: -10.3050, lon: 40.2170 };
            break;
        case "Mbeya Urban":
            coordinates = { lat: -8.8910, lon: 33.4810 };
            break;
        case "Mbeya Rural":
            coordinates = { lat: -8.8900, lon: 33.5000 };
            break;
        case "Lindi Urban":
            coordinates = { lat: -10.0216, lon: 39.2904 };
            break;
        case "Lindi Rural":
            coordinates = { lat: -10.1100, lon: 39.4500 };
            break;
        case "Sumbawanga":
            coordinates = { lat: -8.9960, lon: 29.2026 };
            break;
        case "Nkasi":
            coordinates = { lat: -8.7422, lon: 29.7847 };
            break;
        case "Kabwe":
            coordinates = { lat: -9.0500, lon: 30.0000 }; 
            break;
        case "Rukwa":
            coordinates = { lat: -8.8100, lon: 29.4500 }; 
            break;
        case "Kilimanjaro":
            coordinates = { lat: -3.0674, lon: 37.3556 };
            break;
        case "Moshi District":
            coordinates = { lat: -3.3404, lon: 37.3408 };
            break;
        case "Moshi Urban District":
            coordinates = { lat: -3.3422, lon: 37.3424 };
            break;
        case "Rombo":
            coordinates = { lat: -3.4200, lon: 37.3000 };
            break;
        case "Hai":
            coordinates = { lat: -3.4755, lon: 37.3810 };
            break;
        case "Same":
            coordinates = { lat: -4.3035, lon: 37.7347 };
            break;
        case "Mwanga":
            coordinates = { lat: -4.9138, lon: 37.5419 };
            break;

        case "Kagera":
            coordinates = { lat: -2.8590, lon: 31.0650 };
            break;
        case "Bukoba":
            coordinates = { lat: -1.3333, lon: 31.8000 };
            break;
        case "Biharamulo":
            coordinates = { lat: -2.4135, lon: 30.7520 };
            break;
        case "Ngara":
            coordinates = { lat: -2.8297, lon: 30.4548 };
            break;
        case "Karagwe":
            coordinates = { lat: -2.1832, lon: 30.3032 };
            break;
        case "Misenyi":
            coordinates = { lat: -1.9262, lon: 30.7936 };
            break;
        case "Rugogola":
            coordinates = { lat: -2.7865, lon: 31.0653 };
            break;

        case "Katavi":
            coordinates = { lat: -6.2032, lon: 31.1466 };
            break;
        case "Mpanda":
            coordinates = { lat: -6.3739, lon: 31.3912 };
            break;
        case "Nsimbo":
            coordinates = { lat: -6.2630, lon: 31.3632 };
            break;
        case "Tanganyika":
            coordinates = { lat: -6.4584, lon: 31.1671 };
            break;

        case "Iringa":
            coordinates = { lat: -7.7500, lon: 35.7000 };
            break;
        case "Iringa District":
            coordinates = { lat: -7.8700, lon: 35.7020 };
            break;
        case "Mufindi":
            coordinates = { lat: -8.0521, lon: 35.6002 };
            break;
        case "Kilolo":
            coordinates = { lat: -7.5641, lon: 35.4691 };
            break;
        case "Pangani":
            coordinates = { lat: -8.1755, lon: 35.9340 };
            break;
        case "Ludewa":
            coordinates = { lat: -9.2273, lon: 36.2264 };
            break;

        case "Ruvuma":
            coordinates = { lat: -10.2203, lon: 35.5904 };
            break;
        case "Songea":
            coordinates = { lat: -10.6935, lon: 35.6456 };
            break;
        case "Songea Urban":
            coordinates = { lat: -10.6935, lon: 35.6354 };
            break;
        case "Mbinga":
            coordinates = { lat: -10.4366, lon: 35.2595 };
            break;
        case "Namtumbo":
            coordinates = { lat: -10.7539, lon: 35.1871 };
            break;
        case "Tunduru":
            coordinates = { lat: -10.9780, lon: 36.0605 };
            break;

        case "Singida":
            coordinates = { lat: -4.7836, lon: 34.7360 };
            break;
        case "Singida District":
            coordinates = { lat: -4.7210, lon: 34.7200 };
            break;
        case "Ikungi":
            coordinates = { lat: -4.4753, lon: 34.7880 };
            break;
        case "Manyoni":
            coordinates = { lat: -5.0000, lon: 34.7000 };
            break;
        case "Mpimbwe":
            coordinates = { lat: -4.7333, lon: 34.8333 };
            break;
        case "Katesh":
            coordinates = { lat: -4.8220, lon: 34.6234 };
            break;

        case "Morogoro":
            coordinates = { lat: -6.8235, lon: 37.6592 };
            break;
        case "Morogoro District":
            coordinates = { lat: -6.9082, lon: 37.6235 };
            break;
        case "Morogoro Urban":
            coordinates = { lat: -6.8741, lon: 37.6577 };
            break;
        case "Kilombero":
            coordinates = { lat: -8.1633, lon: 36.8546 };
            break;
        case "Ulanga":
            coordinates = { lat: -8.4200, lon: 36.7942 };
            break;
        case "Mvomero":
            coordinates = { lat: -6.8111, lon: 37.7505 };
            break;

        case "Njombe":
            coordinates = { lat: -8.5000, lon: 35.5000 };
            break;
        case "Njombe District":
            coordinates = { lat: -8.5000, lon: 35.5000 };
            break;
        case "Ludewa":
            coordinates = { lat: -9.2273, lon: 36.2264 };
            break;
        case "Makambako":
            coordinates = { lat: -8.6321, lon: 35.3433 };
            break;
        case "Wanging'ombe":
            coordinates = { lat: -8.5110, lon: 35.7400 };
            break;
        case "Kilolo":
            coordinates = { lat: -7.5641, lon: 35.4691 };
            break;

        case "Songwe":
            coordinates = { lat: -8.6175, lon: 32.6975 };
            break;
        case "Songwe District":
            coordinates = { lat: -8.7300, lon: 32.9000 };
            break;
        case "Mbozi":
            coordinates = { lat: -8.7265, lon: 33.1526 };
            break;
        case "Chunya":
            coordinates = { lat: -8.9813, lon: 33.6783 };
            break;
        case "Ileje":
            coordinates = { lat: -8.3750, lon: 32.9000 };
            break;
        case "Mara":
            coordinates = { lat: -1.7872, lon: 34.2024 };
            break;
        case "Bunda":
            coordinates = { lat: -2.0400, lon: 34.7111 };
            break;
        case "Musoma":
            coordinates = { lat: -1.5110, lon: 33.7969 };
            break;
        case "Tarime":
            coordinates = { lat: -1.4292, lon: 34.3139 };
            break;
        case "Serengeti":
            coordinates = { lat: -2.0000, lon: 34.5833 };
            break;
        case "Sengerema":
            coordinates = { lat: -2.1792, lon: 33.8111 };
            break;
        case "Tabora":
            coordinates = { lat: -6.6000, lon: 32.8000 };
            break;
        case "Tabora Urban":
            coordinates = { lat: -6.6000, lon: 32.9000 };
            break;
        case "Tabora Rural":
            coordinates = { lat: -6.5000, lon: 32.7000 };
            break;
        case "Igunga":
            coordinates = { lat: -6.5710, lon: 33.0530 };
            break;
        case "Nzega":
            coordinates = { lat: -6.3436, lon: 33.1285 };
            break;
        case "Urambo":
            coordinates = { lat: -6.6955, lon: 32.8234 };
            break;
        case "Kaliua":
            coordinates = { lat: -6.8967, lon: 32.6619 };
            break;


    }

    console.log(`Setting map view to coordinates: ${coordinates.lat}, ${coordinates.lon}`);

    const location = new Microsoft.Maps.Location(coordinates.lat, coordinates.lon);

    map.setView({ center: location, zoom: 10 });

    if (!userPin) {
        userPin = new Microsoft.Maps.Pushpin(location, {
            title: zoneSite,
            color: 'red'
        });
        map.entities.push(userPin);
    } else {
        userPin.setLocation(location);
        userPin.setOptions({ title: zoneSite });
    }

    DotNet.invokeMethodAsync('ComnetBillingApp', 'UpdateLatLonFields', coordinates.lat.toString(), coordinates.lon.toString())
        .then(() => console.log("Lat/Lon fields updated"))
        .catch(err => console.error(err));
}

let regionMap = null;
let isMapReady = false;

window.initBingMaps = function () {
    isMapReady = true;
    //console.log("Bing Maps API fully loaded");
};

window.loadRegionMap = function (regions) {
    if (!document.getElementById('_RegionMap')) {
        setTimeout(() => window.loadRegionMap(regions), 100);
        return;
    }

   
    if (!isMapReady || typeof Microsoft === 'undefined' || typeof Microsoft.Maps === 'undefined') {
        console.log('Bing Maps not ready, retrying...');
        setTimeout(() => window.loadRegionMap(regions), 100);
        return;
    }

    if (!regionMap) {
        try {
            regionMap = new Microsoft.Maps.Map('#_RegionMap', {
                credentials: 'Ai91jWSRNz5im-pmAC9VFfiJ3M60rgABhneQuAqdpKfvjnnGnXVrfrcA_xLcj8j2',
                center: new Microsoft.Maps.Location(-6.2, 35.7),
                mapTypeId: Microsoft.Maps.MapTypeId.grayscale,
                zoom: 6,
                enableClickableLogo: false,
                showTermsLink: false
            });
            console.log("Map initialized successfully");
        } catch (e) {
            console.error("Map initialization failed:", e);
            setTimeout(() => window.loadRegionMap(regions), 100);
            return;
        }
    }

    plotRegions(regions);
};

function plotRegions(regions) {
    if (!regionMap) {
        console.error("Map not initialized");
        return;
    }

    regionMap.entities.clear();

    const regionsWithCustomers = regions.filter(region =>
        (region.SiteCount || region.siteCount || 0) > 0
    );

    if (regionsWithCustomers.length === 0) {
        console.log("No regions with customers found");
        return;
    }

    // Load search module if ikitakiwa
    Microsoft.Maps.loadModule('Microsoft.Maps.Search', function () {
        const searchManager = new Microsoft.Maps.Search.SearchManager(regionMap);
        const locations = [];
        let activeInfobox = null;

        regionsWithCustomers.forEach(region => {
            const regionName = region.Name || region.name;
            const siteCount = region.SiteCount || region.siteCount;
            const query = `${regionName}, Tanzania`;

            const requestOptions = {
                where: query,
                callback: function (geocodeResult) {
                    if (geocodeResult?.results?.length > 0) {
                        const location = geocodeResult.results[0].location;
                        locations.push(location);

                       
                        const pushpin = new Microsoft.Maps.Pushpin(location, {
                            title: regionName,
                            color: 'green',
                            text: siteCount.toString()
                        });

                        const infobox = new Microsoft.Maps.Infobox(location, {
                            visible: false,
                            title: regionName,
                            description: `
                                <div>
                                    <p><strong>Region:</strong> ${regionName}</p>
                                    <p><strong>Customers:</strong> ${siteCount}</p>
                                </div>
                            `
                        });

                        // "handler"
                        Microsoft.Maps.Events.addHandler(pushpin, 'click', function () {
                            if (activeInfobox) activeInfobox.setOptions({ visible: false });
                            infobox.setOptions({ visible: true });
                            activeInfobox = infobox;
                        });

                        regionMap.entities.push(pushpin);
                        regionMap.entities.push(infobox);

                        // Adjust view when all locations are added
                        if (locations.length === regionsWithCustomers.length) {
                            const bounds = Microsoft.Maps.LocationRect.fromLocations(locations);
                            regionMap.setView({ bounds: bounds, padding: 50 });
                        }
                    } else {
                        console.warn("Geocode failed for:", query);
                    }
                },
                errorCallback: function (e) {
                    console.error("Geocode error:", query, e);
                }
            };

            searchManager.geocode(requestOptions);
        });
    });
}


// Optional detail view handler
function highlightMapRegion(regionName) {
    console.log("Viewing details for", regionName);
    // Your custom logic here
}





