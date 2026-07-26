using System;

namespace Concurso.FGV.Abstractions
{
    public interface ICommandHandler<TCommand, TCommandResult>
    {
        TCommandResult Handle(TCommand command);
    }
}
