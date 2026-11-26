using Lexico;
namespace Sintatico.Nodes
{
    // <conjunto_dados> ::= ABRE_TUPLA <itens_dados> FECHA_TUPLA
    public class ConjuntoDado(Token token) : Node(token)
    {
        public List<Dado> Itens { get; set; } = [];
        public override string Descricao => $"<conjunto_dados> [ ]";
        public override IEnumerable<Node> Filhos => Itens;
    }
}
