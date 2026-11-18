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
        public static Primitivo GetPrimitivoFromLiteral(Literal literal)
        {
            return GetPrimitivoFromToken(literal.Token);
        }
        public static Primitivo GetPrimitivoFromToken(Token token)
        {
            return GetPrimitivoFromTokenType(token.Tipo, token.Linha, token.Coluna);
        }
        public static Primitivo GetPrimitivoFromTokenType(TokenType type, int linha, int coluna) => type switch
        {
            TokenType.TextoLiteral => Primitivo.Texto,
            TokenType.NumeroInteiro => Primitivo.Inteiro,
            TokenType.NumeroReal => Primitivo.Real,
            TokenType.Booleano => Primitivo.Booleano,
            _ => throw new ErroSemantico($"TokenType não encontrado", "", linha, coluna)
        };
    }
}
