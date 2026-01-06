using Azure.Messaging.ServiceBus;
using FCG.Shared.EventLog.Publisher;
using FCG.Shared.EventLog.Publisher.MongoDB;
using FCG.Shared.EventService.Publisher;
using FCG.Shared.EventService.Publisher.ServiceBus;
using FCG_Libraries.Application.Shared.Interfaces;
using FCG_Libraries.Infrastructure.Libraries.Repositories;
using FCG_Libraries.Infrastructure.Shared.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace FCG_Libraries.Infrastructure.Shared
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            var connectionStringServiceBus = configuration["ServiceBus:ConnectionString"];
            var connectionStringMongodb = configuration["Mongodb:ConnectionString"];

            services.AddSingleton(new ServiceBusClient(connectionStringServiceBus));
            services.AddSingleton(new MongoClient(connectionStringMongodb));

            services.AddScoped<IEventServicePublisher>(sp =>
            {
                var client = sp.GetRequiredService<ServiceBusClient>();
                return new ServiceBusEventPublisher(client);
            });

            services.AddScoped<IEventLogPublisher>(sp =>
            {
                var client = sp.GetRequiredService<MongoClient>();
                var databaseName = configuration["Mongodb:DatabaseName"];
                var collectionName = configuration["Mongodb:CollectionName"];

                return new MongoDBEventLogPublisher(client, databaseName!, collectionName!);
            });

            services.AddScoped<ILibraryRepository, LibraryRepository>();

            return services;
        }
    }
}
