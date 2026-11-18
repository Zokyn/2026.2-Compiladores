using Lexico;

namespace Sintatico.Nodes
{
    public class Documento(Token token) : Node(token)
    {
        public List<Node> Corpo { get; } = new();
        public override string Descricao => "(RAIZ) Documento";
        public override IEnumerable<Node> Filhos => Corpo;
    }
}
