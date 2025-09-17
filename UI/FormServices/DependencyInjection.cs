using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.DataAccess.Repositories;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.Services.InterfacesServices;
using EmployeeStatsViewer.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using EmployeeStatsViewer.UI.FromServices;

namespace EmployeeStatsViewer.UI.FormServices
{
    static class DependencyInjection
    {
        public static IServiceCollection Configure(this IServiceCollection services)
        {
            services.AddScoped<CompanyDbContext>(sp =>
            {
                var cs = Properties.Settings.Default.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs))
                    throw new InvalidOperationException("ConnectionString не задан!");
                return new CompanyDbContext();
            });

            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeStatisticRepository, EmployeeStatisticRepository>();

            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<IStatusService, StatusService>();
            services.AddScoped<IEmployeeStatisticService, EmployeeStatisticService>();

            services.AddScoped<FormDependencies>();

            services.AddScoped<MainForm>();

            return services;
        }
    }
}
