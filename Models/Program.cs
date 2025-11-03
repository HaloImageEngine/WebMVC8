using WebMVC8.Data;
using Microsoft.EntityFrameworkCore;

namespace WebMVC8 // ← or remove the namespace wrapper entirely; avoid .Models here
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // ✅ Register the EF Core DbContext used by your controllers
            builder.Services.AddDbContext<TrainingDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("TrainingDb")));
            // ^ ensure this key exists in appsettings.json exactly as "TrainingDb"

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            // If your template has static assets helpers, keep these:
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
               .WithStaticAssets();

            // (If your template does NOT have those helpers, use the classic:)
            // app.UseStaticFiles();
            // app.MapControllerRoute(
            //     name: "default",
            //     pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
