using dayLab.Models;
using dayLab.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace dayLab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ICourse, CourseRepository>();
            builder.Services.AddScoped<IDepartment, DepartmentRepository>();
            builder.Services.AddDbContext<ITIDbContext>(optionbuilder => {
                optionbuilder.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
            builder.Services.AddSession();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();
 
            app.MapControllerRoute("Route1", "r1/{traineeId:int}/{Cid:int}/{id?}",
                           new { controller = "Student", action = "StudentResult" });           
                        app.UseSession();  
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
