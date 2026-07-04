using RoutePulse.OrderService.Models;
using ITI.RoutePulse.VehicleService.Protos;

namespace RoutePulse.OrderService.Tests;

public class VehicleStoreTests
{
    [Fact]
    public void AddVehicle_StoresVehicleAndReturnsItById()
    {
        var store = new VehicleStore();
        var vehicle = new Vehicle { VehicleId = "vehicle-1", PlateNumber = "ABC-123" };

        store.Add(vehicle);

        Assert.True(store.TryGet("vehicle-1", out var stored));
        Assert.NotNull(stored);
        Assert.Equal("ABC-123", stored!.PlateNumber);
    }
}
