using Demo.SignalR;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true)
                .AllowCredentials()));

builder.Services.AddSignalR(options => options.EnableDetailedErrors = true);
builder.Services.AddHealthChecks();

var app = builder.Build();


app.UseCors();

app.MapHealthChecks("/healthz");
app.MapHub<DemoHub>("/demo-hub");
app.MapEndpoints();

await app.RunAsync();
