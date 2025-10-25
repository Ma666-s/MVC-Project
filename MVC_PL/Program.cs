using Microsoft.EntityFrameworkCore;
using MVC_BLL.Common.MappingProfiles;
using MVC_BLL.Services.DepartmentService;
using MVC_BLL.Services.EmployeeService;
using MVC_DAL.Contexts;
using MVC_DAL.Reposatories.DepartmentRepo;
using MVC_DAL.Reposatories.EmployeeRepo;

namespace MVC_PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            );
            builder.Services.AddScoped<IDepartmentReposatory, DepartmentReposatory>();
            builder.Services.AddScoped<IDepartmentService, DepartmentServices>();
            builder.Services.AddScoped<IEmployeeReposatory,  EmployeeReposatory>();
            builder.Services.AddScoped<IEmployeeService, EmployeeServices>();
            builder.Services.AddAutoMapper(m => m.AddMaps(typeof(ProjectMapperProfile).Assembly));
            var app = builder.Build();

           

            
            app.UseRouting();


            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
