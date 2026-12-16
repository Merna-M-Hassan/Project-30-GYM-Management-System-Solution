using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Contexts;
using Project_30_GYM_Management_System.Repositories;
using Project_30_GYM_Management_System.Repositories.Contract;

namespace Project_30_GYM_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // 1. Register the DbContext (reads connection string from appsettings.json)
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            // 2. Register the Repository (maps the interface to the concrete class)
            //The DI Container,  I have a rule that says whenever someone asks for IPlanRepository, I must give them PlanRepository.
            // "When someone asks for the Interface, give them the Class."
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();


            // 3. Register Controllers
            // Add services to the container.
            builder.Services.AddControllersWithViews();   //DI let CLR to inject an object from the Controller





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
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
