// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your Javascript code.
var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

connection.on("Sent", function (message) {
    console.log(message)
});

document.getElementById("sendButton").addEventListener("click", function (event) {
    var message = document.getElementById("messageInput").value;
    connection.invoke("Send", message).catch(function (err) {
        return console.error(err.toString());
    });
    event.preventDefault();
});