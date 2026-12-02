namespace Semantico
{
    public class TabelaSimbolos
    {
        private readonly Stack<Dictionary<string, Simbolo>> _escopos = new();

        public TabelaSimbolos()
        {
            EnterEscopo();
        }
        public IEnumerable<Simbolo> GetAllSimbolos() => _escopos.SelectMany(escopo => escopo.Values);
        public IEnumerable<string> GetAllStrings() => _escopos.SelectMany(escopo => escopo.Keys);

        public void EnterEscopo() => _escopos.Push(new Dictionary<string, Simbolo>());

        public void ExitEscopo()
        {
            if (_escopos.Count > 0)
                _escopos.Pop();
        }

        /// <summary></summary>
        public bool Inserir(Simbolo simbolo)
        {
            var escopoAtual = _escopos.Peek();
            if (escopoAtual.ContainsKey(simbolo.Identificador))
                return false; // Já existe um símbolo com o mesmo identificador no escopo atual

            escopoAtual[simbolo.Identificador] = simbolo;
            return true;
        }

        public Simbolo? Buscar(string nome)
        {
            foreach (var escopo in _escopos)
            {
                if (escopo.TryGetValue(nome, out var simbolo))
                    return simbolo;
            }
            return null;
        }
    }
}
