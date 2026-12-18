using QuerySenseApp.Application.Briefing;
using QuerySenseApp.Application.Evals;

namespace QuerySenseApp.Application
{
    public static class ApplicationServices
    {
        /// <summary>Registers the use cases. Everything they depend on is an interface implemented in Infrastructure.</summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton<IBriefingRunner, BriefingRunner>();
            services.AddScoped<EvalRunner>();
            return services;
        }
    }
}
