using FixDesk.Application.Common.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FixDesk.Application
{
    public static class ApplicationService
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection service)
        {
            service.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationService).Assembly));
            service.AddTransient(typeof(IPipelineBehavior<,>), typeof(SaveChangesBehavior<,>));
            return service;
        }
    }
}
