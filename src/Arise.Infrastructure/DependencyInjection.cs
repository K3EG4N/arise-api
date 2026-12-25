using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Infrastructure.FileReaders;
using Arise.Infrastructure.Persistence;
using Arise.Infrastructure.Persistence.Repositories;
using Arise.Infrastructure.Persistence.UnitOfWork;
using Arise.Infrastructure.Queue;
using Arise.Infrastructure.Security;
using Arise.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arise.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AriseDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
            // services.AddScoped<ICurrentUserService, CurrentUserService>();

            //CUSTOM REPOSITORY
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IAreaRepository, AreaRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IPositionRepository, PositionRepository>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISettingRepository, SettingRepository>();

            //STORAGE
            services.AddSingleton<BlobContainerProvider>();
            services.AddScoped<IFileStorageService, AzureBlobStorageService>();

            //SERVICES
            services.AddScoped<IExcelService, ExcelService>();
            services.AddSingleton<IQueueService, QueueService>();

            return services;
        }
    }
}
