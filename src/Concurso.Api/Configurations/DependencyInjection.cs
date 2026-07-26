using Concurso.FGV.Data.Repositorios;
using Concurso.FGV.Dominio.Repositorios;

namespace Concurso.Api.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositorios(this IServiceCollection services)
        {
            services.AddScoped<IConcursoRepositorio, ConcursoRepositorio>();
            return services;
        }
    }
}
