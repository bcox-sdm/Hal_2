using Essentium3D.Hse240.API.Configurations.grpcService;
using Essentium3D.Hse240.API.Configurations.Printer;

var builder = WebApplication.CreateBuilder(args);

// Additional configuration is required to successfully run gRPC on macOS.
// For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682

// Add services to the container.
builder.Services.AddgRPCServices();
builder.Services.AddPrinterHandlers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.AddgRPCServices();


app.Run();
