using Demo.NativeWebsockets;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true)
                .AllowCredentials()));

builder.Services.AddSingleton<ConnectionManager>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseCors();
app.UseWebSockets();

app.MapHealthChecks("/healthz");
app.MapDemoWebSocket("/demo-ws");
app.MapEndpoints();

await app.RunAsync();
