using Microsoft.AspNetCore.SignalR.Client;

// <summary>
// This is a simple console application that connects to a SignalR hub and listens for messages.
// It is used for testing purposes to verify that the hub is working correctly.
// </summary>

var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:5001/api/conversation")
    .Build();

connection.On<string, string>("ReceivePatientMessage", (sessionId, message) =>
{
    Console.WriteLine($"Session: {sessionId}");
    Console.WriteLine($"Message: {message}");
});

await connection.StartAsync();

Console.WriteLine("Connected");

await connection.InvokeAsync("JoinSession", "4");

Console.ReadLine();

