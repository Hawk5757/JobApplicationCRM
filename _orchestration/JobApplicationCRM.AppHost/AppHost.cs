var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.JobApplicationCRM_Api>("api");

builder.Build().Run();