using Xunit;

public class ShipmentTests
{
    [Fact]
    public void ValidShipment_ShouldReturnTrue()
    {
        var request = new ShipmentRequest(
            "Demo Customer", "Gebze", 100
        );

        Assert.True(request.IsValid());
    }

    [Theory]
    [InlineData("", "Gebze", 100)]
    [InlineData("Demo Customer", "", 100)]
    [InlineData("Demo Customer", "Gebze", 0)]
    [InlineData("Demo Customer", "Gebze", -10)]
    public void InvalidShipment_ShouldReturnFalse(
        string customer,
        string destination,
        int boxCount)
    {
        var request = new ShipmentRequest(
            customer, destination, boxCount
        );

        Assert.False(request.IsValid());
    }
}
