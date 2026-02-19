var builder = DistributedApplication.CreateBuilder(args);

// SQL Server database container
var sqlServer = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);

var database = sqlServer.AddDatabase("InventoryIntelligenceDb");

// Web API project with database reference
var webApi = builder.AddProject<Projects.Web>("webapi")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
