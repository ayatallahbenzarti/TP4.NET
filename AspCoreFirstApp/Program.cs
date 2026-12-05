using AspCoreFirstApp.Data;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDbContext<RentalDbContext>(options =>

        options.UseSqlServer(

            builder.Configuration.GetConnectionString("DefaultConnection2")));

            var mongoConnection = builder.Configuration["MongoDb:ConnectionString"]
    ?? throw new InvalidOperationException("MongoDb:ConnectionString manque.");

            builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConnection));
            builder.Services.AddSingleton<ReviewService>();
            builder.Services.AddScoped<RentalService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            /*app.MapControllerRoute(
    name: "movie-release",
    pattern: "Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}",
    defaults: new { controller = "Movie", action = "ByRelease" });*/
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            //Mongo
            if (app.Environment.IsDevelopment())
            {
                app.MapGet("/test-mongo", async (IMongoClient client) =>
                {
                    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

                    await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(
                        new BsonDocument("ping", 1),
                        cancellationToken: timeout.Token);

                    return "Connexion MongoDB OK";
                });
            }

            app.Run();
        }
    }
}
