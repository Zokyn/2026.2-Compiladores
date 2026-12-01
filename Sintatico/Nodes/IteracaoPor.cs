using Lexico;

namespace Sintatico.Nodes
{
    public class IteracaoPor(Token token) : Node(token)
    {
        public string Iterador { get; set; } = string.Empty;
        public Condicao CondicaoParada { get; set; } = null!;
        public Passo Passo { get; set; } = null!;
        public List<Node> Corpo { get; } = new();
        public override string Descricao => $"<iteracao> por {Iterador}{CondicaoParada}";
        public override string ToString() => Descricao;
        public override IEnumerable<Node> Filhos
        {
            get
            {
                yield return CondicaoParada;
                yield return Passo;
                foreach(var elemento in Corpo)
                    yield return elemento;
            }
        }
    }
}
