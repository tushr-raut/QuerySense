using Microsoft.EntityFrameworkCore;
using QuerySenseApp.Application.Agent;
using QuerySenseApp.Application.Briefing;
using QuerySenseApp.Application.Evals;
using QuerySenseApp.Application.Stages;
using QuerySenseApp.Infrastructure.AI;
using QuerySenseApp.Infrastructure.Briefing;
using QuerySenseApp.Infrastructure.Evals;
using QuerySenseApp.Infrastructure.Memory;
using QuerySenseApp.Infrastructure.Persistence;

namespace QuerySenseApp.Infrastructure
{
    public static class InfrastructureServices
    {
        /// <summary>Registers every implementation of an Application interface: database, LLM agent, memory, briefing, evals.</summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StageDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IStageRepository, StageRepository>();

            services.AddSingleton<IConversationMemoryStore, InMemoryConversationStore>();
            services.AddSingleton<IBriefingStore, InMemoryBriefingStore>();
            services.AddSingleton<IBriefingNotifier, LogBriefingNotifier>();
            services.AddHostedService<DailyBriefingService>();

            services.AddSingleton<IEvalCaseSource, JsonEvalCaseSource>();

            // LLM provider, scoped Kernel, StagePlugin, filters and the agent service
            services.AddSemanticKernelAgent(configuration);

            return services;
        }
    }
}
