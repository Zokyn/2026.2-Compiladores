using Core;
using Lexico;
using Sintatico.Nodes;
namespace Semantico
{
    internal class Utils
    {
        public static PrimitivoTipo GetPrimitivoFromLiteral(Literal literal)
        {
            return GetPrimitivoFromToken(literal.Token);
        }
        public static PrimitivoTipo GetPrimitivoFromToken(Token token)
        {
            return GetPrimitivoFromTokenType(token.Tipo, token.Linha, token.Coluna);
        }
        public static PrimitivoTipo GetPrimitivoFromTokenType(TokenType type, int linha, int coluna) => type switch
        {
            TokenType.TextoLiteral => PrimitivoTipo.Texto,
            TokenType.NumeroInteiro => PrimitivoTipo.Inteiro,
            TokenType.NumeroReal => PrimitivoTipo.Real,
            TokenType.Booleano => PrimitivoTipo.Booleano,
            _ => throw new ErroSemantico($"TokenType não encontrado", "", linha, coluna)
        };
    }
}
