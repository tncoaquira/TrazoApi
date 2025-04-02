using TrazoApi.Application.Repositories;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services;
using TrazoApi.Application.Services.Interfaces;

namespace TrazoApi.Application.Settings
{
    public static class AppDependencySettings
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //Repositories
             services.AddScoped<IWorkflowRepository, WorkflowRepository>();
             services.AddScoped<IContainerRepository, ContainerRepository>();
             services.AddScoped<INodeRepository, NodeRepository>();
             services.AddScoped<IConnectionRepository, ConnectionRepository>();
             services.AddScoped<IContainerFieldRepository, ContainerFieldRepository>();
             services.AddScoped<IFieldRepository, FieldRepository>();

            //Services
             services.AddScoped<IWorkflowService, WorkflowService>();
             services.AddScoped<IContainerService, ContainerService>();
             services.AddScoped<INodeService, NodeService>();
             services.AddScoped<IFieldService, FieldService>();
             services.AddScoped<IConnectionService, ConnectionService>();
            return services;
        }
    }
}
