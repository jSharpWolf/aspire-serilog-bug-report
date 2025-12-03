using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Host1>("broken-logger-host");
builder.Build().Run();