using System;

namespace Concurso.FGV.Dominio
{
    public class Concurso
    {
        public int Id { private set; get; }

        public string Nome { get; private set; }

        public DateTime DataAbertura { get; private set; }

        public DateTime DataFechamento { get; private set; }

        public int EnderecoId { get; private set; }

        public Endereco Endereco { get; private set; }

        // Configuração do EF
        public Concurso() { }

        private Concurso(int id, string nome, DateTime dataAbertura, DateTime dataFechamento, Endereco endereco)
        {
            Id = id;
            Nome = nome;
            DataAbertura = dataAbertura;
            DataFechamento = dataFechamento;
        }

        public static Concurso Criar(string nome, DateTime dataAbertura, DateTime dataFechamento, string logradouro, string numero, string complemento)
        {
            return new Concurso(0, nome, dataAbertura, dataFechamento, Endereco.Criar(logradouro, numero, complemento));
        }

    }
}
