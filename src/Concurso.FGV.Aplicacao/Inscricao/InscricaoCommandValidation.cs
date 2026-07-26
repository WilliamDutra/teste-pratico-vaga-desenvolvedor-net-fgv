using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Concurso.FGV.Aplicacao.Inscricao
{
    public class InscricaoCommandValidation : AbstractValidator<InscricaoCommand>
    {
        public InscricaoCommandValidation()
        {
            RuleFor(l => l.Nome)
                .NotEmpty()
                .WithMessage("O nome do candidato é obrigatório!");

            RuleFor(l => l.Email)
                .NotEmpty()
                .WithMessage("O e-mail do candidato é obrigatório!");

            RuleFor(l => l.ConcursoId)
                .NotEmpty()
                .WithMessage("O concurso de inscrição é obrigatório!");
        }
    }
}
