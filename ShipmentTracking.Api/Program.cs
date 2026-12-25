using Prometheus;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();

var app = builder.Build();

app.UseRouting();
app.UseHttpMetrics();

var shipments = new ConcurrentDictionary<Guid, Shipment>();

app.Logger.LogInformation("Shipment Tracking API started");

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "Shipment Tracking API",
    studentId = "20252022004"
}));

app.MapGet("/api/shipments", IResult (bool? simulateError) =>
{
    if (simulateError == true &&
        app.Configuration["DEMO_ERRORS"] == "true")
    {
        app.Logger.LogError("Simulated shipment service failure");

        return Results.Problem(
            title: "Simulated service failure",
            statusCode: 500
        );
    }

    app.Logger.LogInformation("Shipment list requested");

    return Results.Ok(shipments.Values.ToArray());
});

app.MapPost("/api/shipments", IResult (ShipmentRequest request) =>
{
    if (!request.IsValid())
    {
        app.Logger.LogWarning("Invalid shipment request received");

        return Results.BadRequest(new
        {
            error = "Customer, destination and positive box count are required."
        });
    }

    var shipment = new Shipment(
        Guid.NewGuid(),
        request.Customer!,
        request.Destination!,
        request.BoxCount,
        "Pending"
    );

    shipments[shipment.Id] = shipment;

    app.Logger.LogInformation(
        "Shipment {ShipmentId} created with {BoxCount} boxes",
        shipment.Id,
        shipment.BoxCount
    );

    return Results.Json(shipment, statusCode: 201);
});

app.MapMetrics();

app.Run();
