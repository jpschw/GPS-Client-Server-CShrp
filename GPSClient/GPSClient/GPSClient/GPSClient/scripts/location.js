
/** Set up the map and find my location. */
function initMap() {

	google.maps.visualRefresh = true;
    
	var mapOptions = {
		zoom: 17,
		center: new google.maps.LatLng(-34.397, 150.644),
        disableDefaultUI: true,
		mapTypeId: google.maps.MapTypeId.ROADMAP
	};
    
	map = new google.maps.Map(document.getElementById('map-canvas'), mapOptions);

    geocoder = new google.maps.Geocoder();

	findMyLocation();
}


/*
* Send current GPS coordinates to server
*/
function sendCurrentCoords() {
    socket.send(JSON.stringify({
        lat: currentLat,
        lng: currentLng,
        name: document.getElementById('username').value
    }));
}


/*
* Find my current location and add a taxi marker to the map.
*/
function findMyLocation() {
	if (navigator.geolocation) {
		navigator.geolocation.getCurrentPosition(function(position) {
	    
            //Make sure coordinates have chances since last send
		    if (currentLat != position.coords.latitude && currentLng != position.coords.longitude) {
		        currentLat = position.coords.latitude;
		        currentLng = position.coords.longitude;
		        sendCurrentCoords();
		    }

            setTimeout(function(){findMyLocation()}, 4000);
            
		}, function() {
			handleNoGeolocation(true);
		});
	}
	else {
		handleNoGeolocation(false); //Browser doesn't support Geolocation
	}
}


function handleNoGeolocation() {
    alert("Error getting current location.");
}

