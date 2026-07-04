using RoutePulse.OrderService.Models;
using Grpc.Core;
using ITI.RoutePulse.VehicleService.Protos;

namespace RoutePulse.OrderService.Services
{
    public sealed class VehicleRegistryService : ITI.RoutePulse.VehicleService.Protos.VehicleRegistryService.VehicleRegistryServiceBase
    {
        private readonly IVehicleStore _repository;

        public VehicleRegistryService(IVehicleStore repository)
        {
            _repository = repository;
        }

        public override Task<VehicleReply> RegisterVehicle(RegisterVehicleRequest request, ServerCallContext context)
        {
            var vehicle = new Vehicle
            {
                VehicleId = Guid.NewGuid().ToString(),
                PlateNumber = request.PlateNumber,
                VehicleType = request.VehicleType,
                CapacityKg = request.CapacityKg,
                IsActive = true
            };

            _repository.Save(vehicle);
            return Task.FromResult(new VehicleReply { Vehicle = vehicle });
        }

        public override Task<VehicleReply> GetVehicle(GetVehicleRequest request, ServerCallContext context)
        {
            if (!_repository.TryGet(request.VehicleId, out var vehicle) || vehicle is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Vehicle not found"));
            }

            return Task.FromResult(new VehicleReply { Vehicle = vehicle });
        }
    }
}
