using Lexico;

namespace Sintatico.Nodes
{
    public class Literal(Token token) : Node(token)
    {
        public string Valor { get; set; } = token.Valor;
        public TokenType Tipo { get; } = token.Tipo | TokenType.TextoLiteral | TokenType.NumeroInteiro | TokenType.NumeroReal | TokenType.Booleano;
        public bool IsTexto => Tipo == TokenType.TextoLiteral;
        public bool IsInteiro => Tipo == TokenType.NumeroInteiro;
        public bool IsReal => Tipo == TokenType.NumeroReal;
        public bool IsBooleano => Tipo == TokenType.Booleano;
        public override string Descricao => $"<literal [{Utils.GetNomeByTokenType(token.Tipo)}]> {Valor}";
    }
}
