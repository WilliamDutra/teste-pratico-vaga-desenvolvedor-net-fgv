using System;

namespace Concurso.FGV.Abstractions
{
    public abstract class Command
    {
        public bool IsValid => Erros.Count > 0 ? false : true;

        public IReadOnlyCollection<string> Erros => _Erros;


        private List<string> _Erros = new List<string>();

        public virtual void Validar()
        {
            throw new NotImplementedException();
        }

        protected void AddError(string errorMessage)
        {
            _Erros.Add(errorMessage);
        }

    }
}
