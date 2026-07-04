using ITI.RoutePulse.OrderService.Protos;

namespace RoutePulse.OrderService.Models
{
    public interface IOrderStore
    {
        void Add(Order order);
        void Save(Order order);
        bool TryGet(string orderId, out Order? order);
        IReadOnlyList<Order> GetAll(DeliveryStatus? statusFilter = null);
        IReadOnlyList<Order> Query(DeliveryStatus? statusFilter = null);
    }

    public sealed class OrderStore : IOrderStore
    {
        private readonly Dictionary<string, Order> _storage = new();

        public void Add(Order order) => Save(order);

        public void Save(Order order)
        {
            _storage[order.OrderId] = order;
        }

        public bool TryGet(string orderId, out Order? order)
        {
            return _storage.TryGetValue(orderId, out order);
        }

        public IReadOnlyList<Order> GetAll(DeliveryStatus? statusFilter = null) => Query(statusFilter);

        public IReadOnlyList<Order> Query(DeliveryStatus? statusFilter = null)
        {
            return statusFilter is null or DeliveryStatus.Unspecified
                ? _storage.Values.ToList()
                : _storage.Values.Where(order => order.Status == statusFilter).ToList();
        }
    }
}
