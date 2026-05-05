using Arc.Dst.CloudTims.Api.Extensions;
using Arc.Dst.CloudTims.Api.Handlers;
using Arc.Dst.CloudTims.Api.Services.Extensions;
using Common.Azure.AppConfiguration.Extensions;
using Common.Azure.KeyVault.Extensions;
using Common.Logger.Extensions;
using Common.Logger.Settings;
using Logger = Common.Logger.Logger;

Logger.InitializeBootstrapLogger();
Logger.LogInformation("Starting CloudTIMs API...");

var builder = WebApplication.CreateBuilder(args);

Logger.LogInformation("Loading configuration settings...");

if (!builder.Environment.IsEnvironment("Local"))
{
    builder.Configuration
            .AddKeyVault();
    builder.Configuration
        .AddAppConfiguration();
}

builder.Configuration.AddEnvironmentVariables();

Logger.LogInformation("Completed loading configuration settings.");
Logger.LogInformation("Begin configuring services for dependency injection...");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSwagger();
builder.Services.AddExceptionHandler<DefaultExceptionHandler>();

builder.Services.AddServices(builder.Configuration);

builder.Services.SetupApiCors(builder.Configuration);
builder.Services.AddApiAuthentication(builder.Configuration);

Logger.LogInformation("Completed configuring services for dependency injection.");
Logger.LogInformation("Begin setting up logger for api...");

builder.Host.UseLogger(builder.Environment.EnvironmentName);

Logger.LogInformation("Completed setting up logger for api.");

var app = builder.Build();
app.UseCorrelationId(CorrelationIdOptions.Default());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.UseSwaggerAndUI();
}

app.UseExceptionHandler(options => { });
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Logger.LogInformation("Completed setup...starting site.");

app.Run();
