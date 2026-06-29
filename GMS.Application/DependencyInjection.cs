using GMS.Application.Interfaces;
using GMS.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GMS.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IMemberService, MemberService>();
            return services;
        }
    }
}