using Core;
using Lexico;
namespace Sintatico.Nodes
{
    public class Dado(Token token, string identificador) : Node(token)
    {
        public string? Valor { get; set; } = null;
        public TiposPrimitivos? Tipo { get; set; } = null;
        public string Identificador { get; set; } = identificador;
        public Node Resto { get; set; } = new Invalido(token);
        public override string Descricao => $"<item_dado> {Identificador}";
        public override IEnumerable<Node> Filhos => [Resto];

    }
}
