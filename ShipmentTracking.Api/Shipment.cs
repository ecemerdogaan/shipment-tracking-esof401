public record Shipment(
    Guid Id,
    string Customer,
    string Destination,
    int BoxCount,
    string Status
);

public record ShipmentRequest(
    string? Customer,
    string? Destination,
    int BoxCount
)
{
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Customer)
            && !string.IsNullOrWhiteSpace(Destination)
            && BoxCount > 0;
    }
}
