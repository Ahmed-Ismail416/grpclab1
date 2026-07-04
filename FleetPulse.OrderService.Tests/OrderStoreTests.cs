using RoutePulse.OrderService.Models;
using ITI.RoutePulse.OrderService.Protos;

namespace RoutePulse.OrderService.Tests;

public class OrderStoreTests
{
    [Fact]
    public void AddOrder_StoresOrderAndReturnsItById()
    {
        var store = new OrderStore();
        var order = new Order { OrderId = "order-1", CustomerName = "Ada" };

        store.Add(order);

        Assert.True(store.TryGet("order-1", out var stored));
        Assert.NotNull(stored);
        Assert.Equal("Ada", stored!.CustomerName);
    }

    [Fact]
    public void GetAllOrders_ReturnsOnlyMatchingStatus()
    {
        var store = new OrderStore();
        store.Add(new Order { OrderId = "a", CustomerName = "A", Status = DeliveryStatus.Pending });
        store.Add(new Order { OrderId = "b", CustomerName = "B", Status = DeliveryStatus.Delivered });

        var filtered = store.GetAll(DeliveryStatus.Pending);

        Assert.Single(filtered);
        Assert.Equal("a", filtered[0].OrderId);
    }
}
