using Mediator;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Application.Behaviors;

namespace WillBoard.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddMediator(options =>
            {
                options.Namespace = "WillBoard.Mediator";
                options.ServiceLifetime = ServiceLifetime.Transient;
            });

            serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));

            return serviceCollection;
        }
    }
}
