using Lexico;

namespace Sintatico.Nodes
{
    public class IteracaoEnquanto(Token token, Condicao parada) : Node(token)
    {
        public Condicao CondicaoParada { get; set; } = parada;
        public List<Node> Corpo { get; } = new();
        public override string Descricao => $"<iteracao> enquanto {CondicaoParada}";
        public override string ToString() => Descricao;
        public override IEnumerable<Node> Filhos
        {
            get
            {
                yield return CondicaoParada;
                foreach(var elemento in Corpo)
                    yield return elemento;
            }
        }
    }
}
