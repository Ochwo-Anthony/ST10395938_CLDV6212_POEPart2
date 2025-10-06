using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    // This is the correct setup for the .NET 8 ASP.NET Core-integrated worker
    .ConfigureFunctionsWebApplication()
    .Build();

host.Run();
