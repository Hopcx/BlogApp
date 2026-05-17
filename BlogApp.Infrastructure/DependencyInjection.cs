using BlogApp.Application.Common.Interfaces;
using BlogApp.Infrastructure.Auth;
using BlogApp.Infrastructure.Persistence;
using BlogApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.UseCompatibilityLevel(110)

                ));

            services.AddScoped<IUnitOfWork, UnitOfWork>(); 
            services.AddScoped<IJwtService, JwtService>();           
            services.AddScoped<ISlugGenerator, SlugGenerator>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
            return services;
        }
    }
}
