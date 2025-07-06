function StaffSummary(chartData) {
    const data = {
        labels: ['Assigned', 'Staff', 'Overdue'],
        datasets: [
            {
                label: 'Total',
                data: [chartData.Assigned, chartData.Staff, chartData.Overdue],
                backgroundColor: [
                    '#FFA500',
                    '#198754',
                    '#0dcaf0'
                ],
                borderWidth: 0,
                cutout: '65%' 
            }
        ]
    };

    const config = {
        type: 'doughnut',
        data: data,
        options: {
            responsive: true,
            plugins: {
                legend: {
                    display: false,
                    position: 'right',
                },
                title: {
                    display: false,
                    text: 'Staff Summary Chart'
                }
            }
        }
    };

    const staffSummaryChart = document.getElementById('StaffSummary');
    new Chart(staffSummaryChart, config);
}


function ActivitySummary(Inprogress, completed) {
    const data = {
        labels: ['In progress', 'Completed'],
        datasets: [
            {
                label: 'Total',
                data: [Inprogress, completed],  
                backgroundColor: [
                    '#0d6efd',
                    '#198754'
                ],
                //borderWidth: 0,
                cutout: '60%'  
            }
        ]
    };

    const config = {
        type: 'doughnut',
        data: data,
        options: {
            responsive: true,
            plugins: {
                legend: {
                    display: false,  
                    position: 'right',
                },
                title: {
                    display: false,  
                    text: 'Activity Summary'
                }
            }
        },
    };

    const activitySummaryChart = document.getElementById('ActivitySummary');
    if (activitySummaryChart) {
        new Chart(activitySummaryChart, config);
    } else {
        console.error("Canvas element not found.");
    }
}

function InquiriesSummary(chartData) {

    const data = {
        labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
        datasets: [
            {
                label: 'Total Customers',  
                data: chartData.customersPerMonth,  
                backgroundColor: 'rgba(75, 192, 192, 0.2)',  
                borderColor: 'rgba(75, 192, 192, 1)',  
                borderWidth: 1
            }
        ]
    };

    const config = {
        type: 'bar',
        data: data,
        options: {
            plugins: {
                title: {
                    display: false,
                    text: 'Monthly Total Customers'
                },
                legend: {
                    display: true
                }
            },
            barThickness: 30,
            responsive: true,
            interaction: {
                intersect: false,
            },
            scales: {
                x: {
                    stacked: true
                },
                y: {
                    stacked: true,
                    beginAtZero: true  
                }
            }
        }
    };

    const inquiriesSummaryChart = document.getElementById('InquiriesSummary');
    new Chart(inquiriesSummaryChart, config);
}


window.loadMap = function () {
    if (typeof Microsoft === "undefined" || typeof Microsoft.Maps === "undefined") {
        console.error("Bing Maps API is not loaded.");
        return;
    }

    initializeMap();
    getCoordinatesFromUserLocation();

    function initializeMap() {
        const defaultCoords = new Microsoft.Maps.Location(-6.1659, 39.2026); // Default coordinates
        map = new Microsoft.Maps.Map('#locationMap', {
            mapTypeId: Microsoft.Maps.MapTypeId.grayscale,
            center: defaultCoords,
            zoom: 10
        });

        mapLoaded = true;
        console.log("Map is loading ");
    }

    function getCoordinatesFromUserLocation() 
    {
        if (!mapLoaded) {
            return;
        }
        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(function (position) {
                const latitude = position.coords.latitude;
                const longitude = position.coords.longitude;

                updateMapWithCoordinates(latitude, longitude);

                document.getElementById('latitudeInput').value = latitude;
                document.getElementById('longitudeInput').value = longitude;
                dotNetObject.invokeMethodAsync('SaveCoordinates', latitude, longitude);
            }, function (error) {
                document.getElementById('ErrorMessage').classList.remove('d-none');
            });

        } else {
            console.error("Geolocation is not supported by this browser.");
            document.getElementById('ErrorMessage').classList.remove('d-none');
        }
    }

    /**weekly status */
    window.renderWeeklyChart = (canvasId, pending, approved, rejected) => {
        const ctx = document.getElementById(canvasId).getContext('2d');
        if (ctx) {
            console.log("[ERROR] data not loading in a week..");
            return;
        }

        new Chart(ctx, {
            type: 'line',
            data: {
                labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
                datasets: [
                    {
                        label: 'Approved Sites',
                        data: approved,
                        borderColor: 'green',
                        backgroundColor: 'transparent',
                        borderWidth: 2,
                        tension: 0.4
                    },
                    {
                        label: 'Rejected Sites',
                        data: rejected,
                        borderColor: 'red',
                        borderDash: [5, 5],
                        backgroundColor: 'transparent',
                        borderWidth: 2,
                        tension: 0.4
                    },
                    {
                        label: 'Pending Sites',
                        data: pending,
                        borderColor: 'orange',
                        backgroundColor: 'transparent',
                        borderWidth: 2,
                        tension: 0.4
                    }
                ]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        display: true
                    }
                }
            }
        });
    };

    //function getCoordinatesFromUserLocation() {
    //    if (!mapLoaded) {
    //        return;
    //    }
    //    setTimeout(function () {
    //        var lat = document.getElementById('latitudeInput');
    //        if (lat != null) {
    //            if (navigator.geolocation) {
    //                navigator.geolocation.getCurrentPosition(function (position) {
    //                    const latitude = position.coords.latitude;
    //                    const longitude = position.coords.longitude;

    //                    updateMapWithCoordinates(latitude, longitude);

    //                    document.getElementById('latitudeInput').value = latitude;
    //                    document.getElementById('longitudeInput').value = longitude;
    //                    dotNetObject.invokeMethodAsync('SaveCoordinates', latitude, longitude);
    //                }, function (error) {
    //                    document.getElementById('ErrorMessage').classList.remove('d-none');
    //                });
    //            } else {
    //                console.error("Geolocation is not supported by this browser.");
    //                document.getElementById('ErrorMessage').classList.remove('d-none');
    //            }
    //        }

    //    }, 100);

    //}


    function updateMapWithCoordinates(latitude, longitude) {
        const newCoords = new Microsoft.Maps.Location(latitude, longitude);
        map.setView({ center: newCoords, zoom: 13 });

        map.entities.clear();

        const userPin = new Microsoft.Maps.Pushpin(newCoords, { color: 'red' });
        map.entities.push(userPin);
    }
};



window.getLocationSite = function (city) {
    setTimeout(function () {
        let mapLoaded = false;

        initializeMap();
        getCoordinatesFromCity();

        function initializeMap() {
            const defaultCoords = new Microsoft.Maps.Location(-6.1659, 39.2026);
            map = new Microsoft.Maps.Map('#Loccustomer', {
                mapTypeId: Microsoft.Maps.MapTypeId.grayscale,
                center: defaultCoords,
                zoom: 10
            });

            mapLoaded = true;
            console.log("Map initialized");
        }

        function getCoordinatesFromCity() {
           
            if (!mapLoaded) {
                console.error('Bing Maps API not loaded yet.');
                return;
            }

            const apiKey = "Ai91jWSRNz5im-pmAC9VFfiJ3M60rgABhneQuAqdpKfvjnnGnXVrfrcA_xLcj8j2";
            const url = `https://dev.virtualearth.net/REST/v1/Locations?q=${encodeURIComponent(city)}&key=${apiKey}`;

            try {
                $.get(url, function (data) {
                    //var data = response.resourceSets[0].resources[0].bbox;
                    if (data.resourceSets && data.resourceSets.length > 0 && data.resourceSets[0].resources.length > 0) {
                        const coordinates = data.resourceSets[0].resources[0].point.coordinates;
                        const latitude = coordinates[0];
                        const longitude = coordinates[1];

                        updateMapWithCoordinates(latitude, longitude);
                    } else {
                        console.error("City not found");
                        document.getElementById('ErrorMessage').classList.remove('d-none');
                    }
                });
            } catch (error) {
                //document.getElementById('ErrorMessage').classList.remove('d-none');
            }
        }

        function updateMapWithCoordinates(latitude, longitude) {
            const newCoords = new Microsoft.Maps.Location(latitude, longitude);
            map.setView({ center: newCoords, zoom: 8 });

            map.entities.clear();

            const userPin = new Microsoft.Maps.Pushpin(newCoords, { color: 'red' });
            map.entities.push(userPin);
        }
    }, 10);
};

//actvity status
window.initActivityChart = function (data) {
    const canvas = document.getElementById('statusChart');
    if (!canvas) {
        console.error("Canvas element with ID 'statusChart' not found.");
        return;
    }

    const ctx = canvas.getContext('2d');
    console.log("Initializing chart with data:", data);

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            datasets: [
                {
                    label: 'Activities',
                    data: data.WeeklyData,
                    backgroundColor: 'rgba(54, 162, 235, 0.5)',
                    borderColor: 'rgba(54, 162, 235, 1)',
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        stepSize: 10
                    }
                }
            }
        }
    });
};

//site status
window.renderWeeklyChart = (canvasId, pending, approved, rejected) => {
    const ctx = document.getElementById(canvasId).getContext('2d');
    if (!ctx) {

        console.warn("canvas does not appear");
        return;
    }

    new Chart(ctx, {
        type: 'line',
        data: {
            labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            datasets: [
                {
                    label: 'Approved Sites',
                    data: approved,
                    borderColor: 'green',
                    backgroundColor: 'transparent',
                    borderWidth: 2,
                    tension: 0.4
                },
                {
                    label: 'Rejected Sites',
                    data: rejected,
                    borderColor: 'red',
                    borderDash: [5, 5],
                    backgroundColor: 'transparent',
                    borderWidth: 2,
                    tension: 0.4
                },
                {
                    label: 'Pending Sites',
                    data: pending,
                    borderColor: 'orange',
                    backgroundColor: 'transparent',
                    borderWidth: 2,
                    tension: 0.4
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    display: true
                }
            }
        }
    });
};

window.showStatus = function (type, message) {
    alert(message);

    // Or console log for debugging
    console.log(`${type}: ${message}`);
};



//window.getLocationMap = function (latitude, longitude) {
//    setTimeout(function () {

//        const mapContainer = document.getElementById('Loccustomer');
//        if (!mapContainer) {
//            return;
//        }

//        if (typeof Microsoft === "undefined" || !Microsoft.Maps) {
//            return;
//        }

//        initializeMap(latitude, longitude);

//        function initializeMap(latitude, longitude) {
//            const defaultCoords = new Microsoft.Maps.Location(-6.1659, 39.2026); // Default laocation if fail to fetch specified coordinates
//            const mapOptions = {
//                mapTypeId: Microsoft.Maps.MapTypeId.grayscale,
//                center: new Microsoft.Maps.Location(latitude || defaultCoords.latitude, longitude || defaultCoords.longitude),
//                zoom: 8
//            };

//            const map = new Microsoft.Maps.Map(mapContainer, mapOptions);
//            mapLoaded = true;

//            updateMapWithCoordinates(latitude, longitude, map);
//        }

//        function updateMapWithCoordinates(latitude, longitude, map) {
//            if (!map) {
//                console.error('Map object is not initialized.');
//                return;
//            }

//            console.log("Updating map with coordinates:", latitude, longitude);

//            if (latitude && longitude) {
//                const newCoords = new Microsoft.Maps.Location(latitude, longitude);

//                map.setView({ center: newCoords, zoom: 7 });

//                map.entities.clear();

//                const userPin = new Microsoft.Maps.Pushpin(newCoords, { color: 'red' });
//                map.entities.push(userPin);

//                console.log("Pushpin added at:", latitude, longitude);
//            } else {
//                console.error("Invalid coordinates provided:", latitude, longitude);
//            }
//        }
//    }, 10);
//};

