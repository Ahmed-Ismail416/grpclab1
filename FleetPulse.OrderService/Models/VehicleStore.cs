using ITI.RoutePulse.VehicleService.Protos;

namespace RoutePulse.OrderService.Models
{
    public interface IVehicleStore
    {
        void Add(Vehicle vehicle);
        void Save(Vehicle vehicle);
        bool TryGet(string vehicleId, out Vehicle? vehicle);
    }

    public sealed class VehicleStore : IVehicleStore
    {
        private readonly Dictionary<string, Vehicle> _storage = new();

        public void Add(Vehicle vehicle) => Save(vehicle);

        public void Save(Vehicle vehicle)
        {
            _storage[vehicle.VehicleId] = vehicle;
        }

        public bool TryGet(string vehicleId, out Vehicle? vehicle)
        {
            return _storage.TryGetValue(vehicleId, out vehicle);
        }
    }
}
