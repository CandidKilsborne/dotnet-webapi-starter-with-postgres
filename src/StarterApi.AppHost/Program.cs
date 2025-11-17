var builder = DistributedApplication.CreateBuilder(args);

// Add PostgreSQL database with persistent volume
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var database = postgres.AddDatabase("starterdb");

// Add the API project
var api = builder.AddProject<Projects.StarterApi_Api>("api")
    .WithReference(database)
    .WaitFor(postgres);

builder.Build().Run();
