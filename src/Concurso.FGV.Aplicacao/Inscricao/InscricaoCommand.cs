using Concurso.FGV.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Concurso.FGV.Aplicacao.Inscricao
{
    public class InscricaoCommand : Command
    {
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Cpf { get; set; } = string.Empty;

        public int CandidatoId { get; set; }

        public int ConcursoId { get; set; }

        public override void Validar()
        {
            var validator = new InscricaoCommandValidation();
            var validation = validator.Validate(this);

            foreach(var erro in validation.Errors)
            {
                AddError(erro.ErrorMessage);
            }
        }

    }
}
