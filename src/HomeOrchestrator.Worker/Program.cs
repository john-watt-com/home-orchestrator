using HomeOrchestrator.Core;
using HomeOrchestrator.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Same env name as home-dashboard. Loads optional .env from repo root when present.
foreach (var envFile in DotEnv.FindEnvFiles(builder.Environment.ContentRootPath))
{
    DotEnv.LoadIfPresent(envFile);
}

builder.Configuration.AddEnvironmentVariables();

builder.Services.Configure<OrchestratorOptions>(
    builder.Configuration.GetSection(OrchestratorOptions.SectionName));

builder.Services.AddSingleton<ISqlHealthCheck, SqlHealthCheck>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
