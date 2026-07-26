using System;

namespace Concurso.FGV.Dominio
{
    public class Inscricao
    {
        public int Id { get; private set; }

        public Usuario Usuario { get; private set; }

        public int UsuarioId { get; private set; }

        public int ConcursoId { get; private set; }

        public Concurso Concurso { get; private set; }

        public bool Paga { get; private set; }

        // Configuração do EF
        public Inscricao() { }

        private Inscricao(int id, int usuarioId, int concursoId, bool paga)
        {
            Id = id;
            UsuarioId = usuarioId;
            ConcursoId = concursoId;
            Paga = paga;
        }

        public static Inscricao Criar(int usuarioId, int concursoId)
        {
            return new Inscricao(0, usuarioId, concursoId, false);
        }

        public void Inscrever(Concurso concurso, Usuario usuario)
        {
            DateTime dataInscricao = DateTime.Now;

            if (dataInscricao < concurso.DataAbertura)
                throw new Exception("O concurso ainda não foi aberto para inscrição!");

            if (dataInscricao > concurso.DataFechamento)
                throw new Exception("O concurso passou da data de inscrição");
        }
        
    }
}
