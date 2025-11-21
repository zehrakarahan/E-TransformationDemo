using E_TransformationDemo.Domain.Interfaces;
using E_TransformationDemo.Infrastructure.Context;
using E_TransformationDemo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Infrastructure.Extentiton
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(
              this IServiceCollection services,
              string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));

           
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();

            return services;
        }


    }
}
