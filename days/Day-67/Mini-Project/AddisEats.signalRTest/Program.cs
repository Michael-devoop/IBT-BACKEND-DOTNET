using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

//Enter the Api url here
Console.Write("Enter Api Url: ");
var apiUrl = Console.ReadLine();

if (string.IsNullOrWhiteSpace(apiUrl))
{
    Console.WriteLine("Api Url is required.");
    return;
}

//Enter the Jwt token here
Console.Write("Enter Jwt Token: ");
var token = Console.ReadLine();

if (string.IsNullOrWhiteSpace(token))
{
    Console.WriteLine("Jwt Token is required.");
    return;
}

//Enter the Order Id here
Console.Write("Enter Order Id: ");
var orderIdText = Console.ReadLine();

if (string.IsNullOrWhiteSpace(orderIdText))
{
    Console.WriteLine("Order Id is required.");
    return;
}

if (!int.TryParse(orderIdText, out var orderId))
{
    Console.WriteLine("Invalid Order Id.");
    return;
}
//Create the SignalR connection
var connection = new HubConnectionBuilder()
    .WithUrl($"{apiUrl.TrimEnd('/')}/hubs/orders", options =>
    {
        options.AccessTokenProvider = () => Task.FromResult(token);
    })
    .WithAutomaticReconnect()
    .Build();

//Listen for messages from the backend
connection.On<JsonElement>(
    "OrderStatusChanged",
    update =>

     {
        var receivedOrderId = update.GetProperty("orderId").GetInt32();
        var Status = update.GetProperty("Status").GetString();

        Console.WriteLine();
        Console.WriteLine("=========================================");
        Console.WriteLine("LIVE ORDER UPDATE RECEIVED");
        Console.WriteLine($"Order ID: {receivedOrderId}");
        Console.WriteLine($"New Status: {Status}");
        Console.WriteLine("=========================================");
     }
);

//when the connection is restored, join the group again

connection.Reconnected += async (string? connectionId) =>
{
    Console.WriteLine("Reconnected to SignalR.");
    await connection.InvokeAsync("Watch", orderId);
    Console.WriteLine($"Watching Order: {orderId} again.");
};