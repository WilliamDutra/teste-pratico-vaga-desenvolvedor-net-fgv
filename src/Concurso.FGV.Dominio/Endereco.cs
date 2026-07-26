using System;

namespace Concurso.FGV.Dominio
{
    public class Endereco
    {
        public int Id { get; private set; }

        public string Logradouro { get; private set; }

        public string Numero { get; private set; }

        public string Complemento { get; private set; }

        // Configuração do EF
        public Endereco() { }

        private Endereco(int id, string logradouro, string numero, string complemento)
        {
            Id = id;
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
        }

        public static Endereco Criar(string logradouro, string numero, string complemento)
        {
            return new Endereco(0, logradouro, numero, complemento);
        }

        public static Endereco Restaurar(int id, string logradouro, string numero, string complemento)
        {
            return new Endereco(id, logradouro, numero, complemento);
        }

    }
}
