using BibliotecaApi.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaApi.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ILivroService, LivroService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IEmprestimoService, EmprestimoService>();

            return services;
        }
    }
}
