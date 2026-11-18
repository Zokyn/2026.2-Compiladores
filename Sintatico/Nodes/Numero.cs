using Lexico;

namespace Sintatico.Nodes
{
    // NUMERO_INTEIRO | NUMERO_REAL
    public class Numero(Token token, bool isReal, string valor) : Node(token)
    {
        public bool Real { get; set; } = isReal;
        public Literal Literal { get; } = new(token, valor, isReal ? TokenType.NumeroReal : TokenType.NumeroInteiro);
        public override string Descricao => Real ? $"(Número Real) {Literal.Valor}f" : $"(Número Inteiro) {Literal.Valor}";
    }
}
