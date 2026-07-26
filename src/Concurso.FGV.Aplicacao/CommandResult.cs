using System;
using Concurso.FGV.Abstractions;

namespace Concurso.FGV.Aplicacao
{
    public class CommandResult : ICommand
    {
        public bool Success { get; private set; }

        public string Message { get; private set; }

        public CommandResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
