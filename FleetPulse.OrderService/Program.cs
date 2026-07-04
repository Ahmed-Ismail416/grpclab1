using RoutePulse.OrderService.Models;
using RoutePulse.OrderService.Services;

namespace RoutePulse.OrderService
{
    public sealed class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGrpc();
            builder.Services.AddSingleton<IOrderStore, OrderStore>();
            builder.Services.AddSingleton<IVehicleStore, VehicleStore>();

            var app = builder.Build();
            ConfigurePipeline(app);
            app.Run();
        }

        private static void ConfigurePipeline(WebApplication app)
        {
            app.MapGrpcService<RouteOperationsService>();
            app.MapGrpcService<VehicleRegistryService>();
            app.MapGet("/health", () => Results.Ok(new { status = "ready" }));
        }
    }
}
