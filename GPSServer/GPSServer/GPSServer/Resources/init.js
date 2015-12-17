var map;

function init() {
    google.maps.visualRefresh = true;
    var mapOptions = {
        center: new google.maps.LatLng(-34.397, 150.644),
        zoom: 10
    };
    map = new google.maps.Map(document.getElementById("map-canvas"), mapOptions);
}

/*
 * Marker Manager
 * Manages all map markers and encapsulates an array of them
 */
var MarkerManager = (function () {
    "use strict";
    var markers = [];

    return {
        addMarker: function (pos, name, base64img) {
            var newMarker = new MarkerWithLabel({
                title:        name,
                id:           name,
                position:     pos,
                draggable:    false,
                raiseOnDrag:  false,
                map:          map,
                labelContent: name,
                size:         new google.maps.Size(48, 48), //size
                origin:       new google.maps.Point(0, 0),//origin of center
                anchor:       new google.maps.Point(0, 48), //base of flagpole
                labelAnchor:  new google.maps.Point(18, 46),
                labelClass: "labels", // the CSS class for the label
                labelStyle: { opacity: 0.80 },
                icon: base64img
            });
            markers.push(newMarker); //add marker to array
            newMarker.setMap(map);   //add marker to map
            newMarker.setAnimation(google.maps.Animation.DROP);
            map.setCenter(pos);
        },
        //Move marker
        moveMarker: function (newPos, name) {
            markers[MarkerManager.getMarkerIndex(name)].setPosition(newPos);
            map.setCenter(markers[MarkerManager.getMarkerIndex(name)].position);
        },
        //Get marker index - Returns index or null if no marker found
        getMarkerIndex: function (name) {
            for (var i = 0; i < markers.length; i++) {
                if (markers[i].title === name) {
                    return i;
                }
            }
            return null;
        },
        //Check if marker exists - Returns true or false
        exists: function (name) {
            for (var i = 0; i < markers.length; i++) {
                if (markers[i].title === name) {
                    return true;
                }
            }
            return false;
        },
        //Remove a marker
        removeMarker: function (name) {
            markers[MarkerManager.getMarkerIndex(name)].setMap(null)
            markers.splice(MarkerManager.getMarkerIndex(name), 1); //Remove from array
        }
    };
}());


/*
 * Proxy function for adding/moving a marker
 */
function placeMarker(lat, lng, name, base64img) {
    var pos = new google.maps.LatLng(lat, lng);

    //Add new marker if it doesn't exist already
    if (MarkerManager.exists(name) === false) {
        MarkerManager.addMarker(pos, name, base64img);
        return;
    }

    //Marker exists already, just move it
    MarkerManager.moveMarker(pos, name);
}


/*
 * Proxy function removing a marker
 */
function removeMarker(name) {
    //Add new marker if it doesn't exist already
    if (MarkerManager.exists(name) === true) {
        MarkerManager.removeMarker(name);
    }
}


//References:
//http://google-maps-utility-library-v3.googlecode.com/svn/tags/markerwithlabel/1.1.9/examples/picturelabel.html