using Lexico;

namespace Sintatico.Nodes
{
    public class Passo(Token token) : Node(token)
    {
        public string Identificador { get; set; } = token.Valor;
        public TokenType Operador { get; set; }
        public Valor? NovoValor { get; set; } // Preenchido apenas se o Operador for TokenType.Atribuidor
        public override string Descricao => $"<passo> {Identificador} {Operador}{(NovoValor != null ? $" {NovoValor}" : "")}";
        public override string ToString() => Descricao;
        public override IEnumerable<Node> Filhos
        {
            get
            {
                if (NovoValor != null)
                {
                    yield return NovoValor;
                }
            }
        }
    }
}
