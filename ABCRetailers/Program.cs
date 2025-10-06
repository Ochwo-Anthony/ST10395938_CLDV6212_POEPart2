using System.Globalization;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Http.Features;

namespace ABCRetailers
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Typed HttpClient for your Azure Functions
            builder.Services.AddHttpClient("Functions", (sp, client) =>
            {
                var cfg = sp.GetRequiredService<IConfiguration>();
                var baseUrl = cfg["Functions:BaseUrl"] ?? throw new InvalidOperationException("Functions:BaseUrl missing");
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api/"); // adjust if you use a different route
                client.Timeout = TimeSpan.FromSeconds(100);
            });

            // Use the typed client (replaces IAzureStorageService everywhere)
            builder.Services.AddScoped<IFunctionsApi, FunctionsApiClient>();

            // Optional: allow larger multipart uploads (images, proofs, etc.)
            builder.Services.Configure<FormOptions>(o =>
            {
                o.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 MB
            });

            //Add Logging
            builder.Services.AddLogging();

            var app = builder.Build();

            //Set culture for decimal handling
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

           
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
