"use strict";
var user;
function getUser(id) {

    var data = JSON.parse(localStorage.getItem("users"));
    console.log(data);
    //var data = JSON.parse();
    user = data[id];
    createConnection();
}

var connection;
function createConnection() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/locationHub", { accessTokenFactory: () => user.token }).build();

    //Disable send button until connection is established
    
    connection.on("Connection", function (message) {
        console.log(message);
    });

    connection.on("Disconnection", function (message) {
        console.log(message);
    });

    connection.on("JoinedTracker", function (message) {
        console.log(message);
    });

    connection.on("UpdatedLocation", function (message) {
        console.log(message);
    });

    connection.start().then(function () {
        //document.getElementById("sendButton").disabled = false;
    }).catch(function (err) {
        return console.error(err.toString());
    });

    document.getElementById("updateLocation").addEventListener("click", function (event) {
        //var groupData = JSON.parse(document.getElementById("groupData").value);
        var locationData = JSON.parse(document.getElementById("locationData").value);
        //user = getUser(parseInt(id));
        console.log("UpdateLocation");
        connection.invoke("UpdateLocation", locationData).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

     document.getElementById("trackLocation").addEventListener("click", function (event) {
        //var groupData = JSON.parse(document.getElementById("groupData").value);
        var locationTracker = parseInt(document.getElementById("locationTracker").value);
        //user = getUser(parseInt(id));
        console.log("JoinTracker");
        connection.invoke("JoinTracker", locationTracker).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

}

function selectUser(event) {
    var id = document.getElementById("userInput").value;
    getUser(parseInt(id));
    console.log(user);
    event.preventDefault();
}





