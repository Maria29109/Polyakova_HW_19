using Polyakova_HW_19.Data;
using Polyakova_HW_19.Services.Implementations;
using Polyakova_HW_19.Services;

namespace Polyakova_HW_19
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<DatabaseContext>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            var app = builder.Build();

            app.MapControllerRoute("default", "{controller=Employee}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
