

/*
* Opens a connection with the server
*/
function connect(){
    try {
        //Connected
        socket.onopen = function() {
            document.getElementById("text_log").innerHTML = '<font color="green">Connected!</font>';
            initMap(); //Initialize GMap and send pos.
        }
        
        //Receive data
        socket.onmessage = function (msg) {
            document.getElementById("text_log").innerHTML = 'Data received: ' + msg.data;
            receiveData(msg.data);		
        }
        
        //Disconnected
        socket.onclose = function () {
            document.getElementById("text_log").innerHTML = 'Unable to reach server.<br><br><font color="red">Disconnected.</font>';
        }
        
    } catch (exception) {
        document.getElementById("text_log").innerHTML = 'Error: ' + exception;
        console.log('Error: ' + exception);
    }
}

$(document).ready(function() {
    connect(); //Open connection.
});



/*
* Parses data from server
*/
function receiveData(data) {
    var command = data;
    if(command == 'update') {
        sendCurrentCoords();
    }
}


function reload() {
    var sURL = unescape(window.location.pathname);
    window.location.href = sURL;
}