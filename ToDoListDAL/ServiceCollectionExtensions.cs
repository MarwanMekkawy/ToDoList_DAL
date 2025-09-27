using Microsoft.Extensions.DependencyInjection;
using ToDoList.DAL.Data.Context;
using ToDoListDAL.Interfaces;
using ToDoListDAL.Repositories;
using Microsoft.EntityFrameworkCore;


namespace ToDoListDAL
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddToDoListDAL(
            this IServiceCollection services,
            string connectionString)
        {
            // Registering DbContext
            services.AddDbContext<ToDoListDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Registering generic repository
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            return services;
        }
    }
}
