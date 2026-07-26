using Concurso.FGV.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Concurso.FGV.Aplicacao.Inscricao
{
    public interface IInscricaoCommand : ICommandHandler<InscricaoCommand, CommandResult>
    {
    }
}
