using BibliotecaApi.Domain.Repositories;
using BibliotecaApi.Infrastructure.Persistence;
using BibliotecaApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaApi.Infrastructure
{
    public static class InjecaoDependecia
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<LivrosDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<ILivroRepository, LivroRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IEmprestimoRepository, EmprestimoRepositoy>();

            return services;
        }

    }
}
