using System;

namespace Concurso.FGV.Dominio
{
    public class Usuario
    {
        public int Id { get; private set; }

        public string Nome { get; private set; }

        public string Cpf { get; private set; }

        public DateTime DataNascimento { get; private set; }

        public string Email { get; private set; }

        // Configuração do EF
        public Usuario() { }

        private Usuario(int id, string nome, string cpf, DateTime dataNascimento, string email)
        {
            Id = id;
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Email = email;
        }

        public static Usuario Criar(string nome, string email, string cpf, DateTime dataNascimento)
        {
            return new Usuario(0, nome, cpf, dataNascimento, email);
        }

    }
}
