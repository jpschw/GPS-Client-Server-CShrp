var map;
var geocoder;

var currentLat = 0;
var currentLng = 0;

var host   = "ws://localhost:9050";
var socket = socket = new WebSocket(host);