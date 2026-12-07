using MongoDB.Driver;
using завдання2.Repositories;

namespace завдання2.Data
{
    public static class MongoDbExtensions
    {
        // Program.cs: builder.Services.AddMongoDb(builder.Configuration);
        public static IServiceCollection AddMongoDb(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetSection("MongoDb").Get<MongoDbSettings>() ?? new MongoDbSettings();

            if (string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException(
                    "Не задано MongoDb:ConnectionString (appsettings.json або User Secrets).");

            // MongoClient потокобезпечний і має існувати в єдиному екземплярі на весь застосунок
            services.AddSingleton<IMongoClient>(_ => new MongoClient(settings.ConnectionString));
            services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(settings.DatabaseName));

            services.AddScoped<IEventRepository, EventRepository>();
            services.AddScoped<ITicketTierRepository, TicketTierRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<DbSeeder>();

            return services;
        }
    }
}
