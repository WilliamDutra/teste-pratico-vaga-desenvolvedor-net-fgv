using Concurso.FGV.Aplicacao.Inscricao;
using Concurso.FGV.Dominio.Repositorios;
using Moq;

namespace Concurso.FGV.Teste
{
    [TestClass]
    public sealed class InscricaoTeste
    {
        [TestMethod]
        public void Deve_inscrever_candidato_com_sucesso()
        {
            // Setup
            var concursoFake = Concurso.FGV.Dominio.Concurso.Criar("Concurso Nacional da Agência de Modernização Administrativa (ANAM)", DateTime.Now, DateTime.Now.AddDays(30), "Alameda dos Cientistas", "500", "Pavilhão C, Espaço Co-working");
            var concursoRepositorio = new Mock<IConcursoRepositorio>();
            concursoRepositorio.Setup(setup => setup.ObterPorId(2))
                               .Returns(concursoFake);

            var usuarioFake = Concurso.FGV.Dominio.Usuario.Criar("Jonh Doe", "jonhdoe@email.com", "1234567891011", DateTime.Parse("1985-07-26"));
            var usuarioRepositorio = new Mock<IUsuarioRepositorio>();
            usuarioRepositorio.Setup(setup => setup.ObterPorEmail("jonhdoe@email.com"))
                              .Returns(usuarioFake);

            // Arrange
            var inscricaoCommand = new InscricaoCommand();
            inscricaoCommand.ConcursoId = 2;
            inscricaoCommand.Email = "jonhdoe@email.com";
            inscricaoCommand.Cpf = "28418325038";
            inscricaoCommand.Nome = "Jonh Doe";

            // Act
            IInscricaoCommand inscricaoCommandHandler = new InscricaoCommandHandler(concursoRepositorio.Object, usuarioRepositorio.Object);
            var resultado = inscricaoCommandHandler.Handle(inscricaoCommand);

            // Assert
            Assert.IsTrue(resultado.Success);
        }

        [TestMethod]
        public void Deve_validar_cpf_do_candidato_como_invalido()
        {
            // Setup
            var concursoFake = Concurso.FGV.Dominio.Concurso.Criar("Concurso Nacional da Agência de Modernização Administrativa (ANAM)", DateTime.Now, DateTime.Now.AddDays(30), "Alameda dos Cientistas", "500", "Pavilhão C, Espaço Co-working");
            var concursoRepositorio = new Mock<IConcursoRepositorio>();
            concursoRepositorio.Setup(setup => setup.ObterPorId(2))
                               .Returns(concursoFake);

            var usuarioFake = Concurso.FGV.Dominio.Usuario.Criar("Jonh Doe", "jonhdoe@email.com", "1234567891011", DateTime.Parse("1985-07-26"));
            var usuarioRepositorio = new Mock<IUsuarioRepositorio>();
            usuarioRepositorio.Setup(setup => setup.ObterPorEmail("jonhdoe@email.com"))
                              .Returns(usuarioFake);

            // Arrange
            var inscricaoCommand = new InscricaoCommand();
            inscricaoCommand.ConcursoId = 2;
            inscricaoCommand.Email = "jonhdoe@email.com";
            inscricaoCommand.Cpf = "123456891011";
            inscricaoCommand.Nome = "Jonh Doe";

            // Act
            IInscricaoCommand inscricaoCommandHandler = new InscricaoCommandHandler(concursoRepositorio.Object, usuarioRepositorio.Object);
            var resultado = inscricaoCommandHandler.Handle(inscricaoCommand);

            // Assert
            Assert.IsFalse(resultado.Success);
            Assert.AreEqual("CPF Invalido", resultado.Message);
        }
    }
}
