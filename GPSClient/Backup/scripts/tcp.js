
/*
* Opens a connection with the server
*/
function connect(){
    try {
        //Connected
        socket.onopen = function() {
            
            var textlog = $("#text_log");
    		textlog.val(textlog.val() + "Connected!\n");
            
            initMap(); //Initialize GMap and send pos.
        }
        
        //Receive data
        socket.onmessage = function(msg) {
            receiveData(msg.data);		
        }
        
        //Disconnected
        socket.onclose = function() {
            //
        }
        
    } catch(exception) {
        console.log('Error: ' + exception);
    }
}
connect(); //Open connection.

	
function sendCurrentCoords() {
    socket.send(JSON.stringify({
        lat: currentLat,
        lng: currentLng
    }));
}


/*
* Parses data from server
*/
function receiveData(data) {
    var command = data;
    if(command == 'update') {
        sendCurrentCoords();
    }
}
