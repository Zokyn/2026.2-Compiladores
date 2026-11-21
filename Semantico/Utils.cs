using Lexico;
using Sintatico.Nodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semantico
{
    internal class Utils
    {
        public static TiposPrimitivos GetPrimitivoFromLiteral(Literal literal)
        {
            return GetPrimitivoFromToken(literal.Token);
        }
        public static TiposPrimitivos GetPrimitivoFromToken(Token token)
        {
            return GetPrimitivoFromTokenType(token.Tipo, token.Linha, token.Coluna);
        }
        public static TiposPrimitivos GetPrimitivoFromTokenType(TokenType type, int linha, int coluna) => type switch
        {
            TokenType.TextoLiteral => TiposPrimitivos.Texto,
            TokenType.NumeroInteiro => TiposPrimitivos.Inteiro,
            TokenType.NumeroReal => TiposPrimitivos.Real,
            TokenType.Booleano => TiposPrimitivos.Booleano,
            _ => throw new ErroSemantico($"TokenType não encontrado", "", linha, coluna)
        };
    }
}
