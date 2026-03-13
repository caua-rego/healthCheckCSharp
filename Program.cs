using healthCheckC_.NETMaui.Bootstrap;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationDiagnostics(builder.Configuration, builder.Environment);

var app = builder.Build();

app.UseApplicationDiagnostics();

app.Run();
