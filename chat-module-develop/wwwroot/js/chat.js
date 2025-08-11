"use strict";
var user;
function getUser(id) {

    var data = JSON.parse(localStorage.getItem("users"));
    console.log(data);
    user = data[id];
    createConnection(1);
}

var connection;
function createConnection(type = 0) {
    if (type == 1) {
        connection = new signalR.HubConnectionBuilder().withUrl("/chatHub", { accessTokenFactory: () => user.token }).build();
    } else {
        connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();
    }

    document.getElementById("sendButton").disabled = true;

    connection.on("ReceiveMessage", function (message) {
        console.log(JSON.stringify(message), message)
    });


    connection.on("Sent", function (message) {
        console.log("From Sent", message)
    });
    
    connection.on("UserStatus", function (message) {
        console.log("From UserStatus", message)
    });
    
    connection.on("Typing", function (message) {
        console.log("From Typing", message)
    });

    connection.on("CreateCall", function (message) {
        console.log("From CreateCall", message)
    });

    connection.on("CreatedCall", function (message) {
        console.log("From CreatedCall", message)
    });

    connection.on("Offer", function (callId, userId, datagram) {
        console.log("From Offer", callId, userId, datagram)
    });

    connection.on("Ringing", function (callId, userId) {
        console.log("From Ringing", callId, userId)
    });

    connection.on("Busy", function (callId, userId) {
        console.log("From Busy", callId, userId)
    });

    connection.on("Available", function (callId, userId) {
        console.log("From Available", callId, userId)
    });

    connection.on("Answer", function (callId, userId, datagram) {
        console.log("From Answer", callId, userId, datagram)
    });

    connection.on("Declined", function (callId, userId) {
        console.log("From Declined", callId, userId)
    });

    connection.on("End", function (callId, userId) {
        console.log("From End", callId, userId)
    });

    connection.on("Call", function (message) {
        console.log("From Call", message)
    });

    connection.on("ReceiveGroupMessage", function (message) {
        console.log("Message", message)
    });

    connection.on("Send", function (message) {
        console.log("Group Message", message)
    });

    connection.on("GroupNotification", function (message) {
        console.log("Group Notification", message)
    });

    connection.on("Notification", function (message) {
        console.log("Notification", message)
    });

    connection.on("JoinedAnonymous", function (message) {
        console.log("JoinedAnonymous", message)
    });

    connection.on("GroupJoined", function (message) {
        console.log("Joining Message", message)
    });

    connection.on("SentMessage", function (message) {
        console.log(message);
    });

    connection.on("UpdateStatus", function (message) {
        console.log(message);
    });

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
        document.getElementById("sendButton").disabled = false;
    }).catch(function (err) {
        return console.error(err.toString());
    });

    document.getElementById("sendButton").addEventListener("click", function (event) {
        var message = { "text": document.getElementById("messageInput").value };
        connection.invoke("SendMessage", message).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

    document.getElementById("privateSendButton").addEventListener("click", function (event) {
        var id = document.getElementById("privateMessageInput").value;
        //user = getUser(parseInt(id));
        var message = { "text": user.name+" say hi privately" };
        connection.invoke("SendPrivateMessage", id, message).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

    document.getElementById("sendToGroup").addEventListener("click", function (event) {
        var groupId = parseInt(document.getElementById("groupId").value);
        var groupMessage = document.getElementById("groupMessage").value;
        var groupType = document.getElementById("groupType").value;
        var attachments = document.getElementById("groupAttachments").value;
        //user = getUser(parseInt(id));
        console.log("Group message")
        var message = { "text": groupMessage, "groupId":groupId, "senderId":user.id, "type": groupType, "attachments":attachments };
        connection.invoke("GroupMessage", message).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

    document.getElementById("openGroup").addEventListener("click", function (event) {
        var id = parseInt(document.getElementById("groupId").value);
        //user = getUser(parseInt(id));
        console.log("Add to Group");
        connection.invoke("AddToGroup", id).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

     document.getElementById("notifyGroup").addEventListener("click", function (event) {
        //var groupData = JSON.parse(document.getElementById("groupData").value);
        var groupData = parseInt(document.getElementById("groupData").value);
        //user = getUser(parseInt(id));
        console.log("NotifyGroup");
        connection.invoke("NotifyGroup", groupData).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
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

    document.getElementById("sendNotification").addEventListener("click", function (event) {
        //var groupData = JSON.parse(document.getElementById("groupData").value);
        var notificationData = JSON.parse(document.getElementById("notificationData").value);

        //user = getUser(parseInt(id));
        console.log("Notification");
        connection.invoke("Notification", notificationData).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });

     document.getElementById("joinAnonymous").addEventListener("click", function (event) {
        //var groupData = JSON.parse(document.getElementById("groupData").value);
        var username = document.getElementById("username").value;
        //user = getUser(parseInt(id));
        console.log("JoinAnonymous");
        connection.invoke("JoinAnonymous", username).catch(function (err) {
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

    document.getElementById("messageInput").addEventListener("keyup", function (event) {
        var id = document.getElementById("userInput").value;
        //user = getUser(parseInt(id));
        var message = { "text": "Typing" };
        connection.invoke("Typing", message).catch(function (err) {
            return console.error(err.toString());
        });
        event.preventDefault();
    });
}

function Typing(groupId) {
    connection.invoke("Typing", groupId).catch(function (err) {
        return console.error(err.toString());
    });
}


function Status(userId) {
    connection.invoke("UserStatus", userId).catch(function (err) {
        return console.error(err.toString());
    });
}

function selectUser(event) {
    var id = document.getElementById("userInput").value;
    if (id != "") {
        getUser(parseInt(id));
        console.log(user);
    } else {
        createConnection(0);
    }
    event.preventDefault();
}





