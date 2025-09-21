using Microsoft.Extensions.DependencyInjection;
using Template.Application.Services;
using Template.Domain.Services;

namespace Template.Application
{
    public static class ApplicationDependency
    {
        public static void AddApplicationDependency(this IServiceCollection services)
        {
            services.AddScoped<IMedicoService, MedicoService>();
        }
    }
}
