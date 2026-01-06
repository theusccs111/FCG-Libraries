using Azure.Messaging.ServiceBus;
using FCG.Shared.EventService.Consumer;
using FCG.Shared.EventService.Consumer.ServiceBus;
using FCG_Libraries.Application.Libraries.Handlers;
using FCG_Libraries.Application.Shared.Interfaces;
using FCG_Libraries.Infrastructure.Libraries.Repositories;
using FCG_Libraries.Infrastructure.Shared.Context;
using Microsoft.EntityFrameworkCore;

namespace FCG_Libraries.Consumer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddConsumerServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            var connectionStringServiceBus = configuration["ServiceBus:ConnectionString"];
            var queueName = configuration["ServiceBus:Queues:LibrariesEvents"];

            services.AddSingleton(new ServiceBusClient(connectionStringServiceBus));

            services.AddScoped<ILibraryRepository, LibraryRepository>();
            
            services.AddScoped<IMessageHandler, LibraryGameDeletedHandler>();
            services.AddScoped<IMessageHandler, LibraryItemCreatedHandler>();
            services.AddScoped<IMessageHandler, LibraryUserDeletedHandler>();
            services.AddScoped<IMessageHandler, LibraryPaymentAprovedHandler>();
            services.AddScoped<IMessageHandler, LibraryPaymentFailedHandler>();

            services.AddScoped<ServiceBusMessageDispatcher>();
            services.AddScoped<IQueueConsumer, QueueConsumer>();

            return services;
        }
    }
}
