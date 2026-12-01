using Lexico;

namespace Sintatico.Nodes
{
    public class IteracaoPara(Token token, string iterador, Node colecao) : Node(token)
    {
        public string Iterador { get; set; } = iterador;
        public Node Colecao { get; set; } = colecao!;
        public List<Node> Corpo { get; } = new();

        public override string Descricao => $"<iteracao> para ({Iterador} em {Colecao}";
        public override string ToString() => Descricao;
        public override IEnumerable<Node> Filhos
        {
            get
            {
                yield return Colecao;
                foreach(var elemento in Corpo)
                    yield return elemento;

            }
        }

    }
}
