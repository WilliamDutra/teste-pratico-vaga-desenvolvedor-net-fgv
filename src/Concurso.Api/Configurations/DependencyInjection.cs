using Concurso.FGV.Aplicacao.Inscricao;
using Concurso.FGV.Data.Repositorios;
using Concurso.FGV.Dominio.Repositorios;

namespace Concurso.Api.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositorios(this IServiceCollection services)
        {
            services.AddScoped<IConcursoRepositorio, ConcursoRepositorio>();
            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            return services;
        }

        public static IServiceCollection AddHandlers(this IServiceCollection services)
        {
            services.AddScoped<IInscricaoCommand, InscricaoCommandHandler>();
            return services;
        }
    }
}
