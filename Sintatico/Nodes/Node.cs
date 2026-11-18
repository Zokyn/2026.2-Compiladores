using Lexico;

namespace Sintatico.Nodes
{
    public abstract class Node
    {
        public Token Token { get; set; }

        public int Linha => Token.Linha;
        public int Coluna => Token.Coluna;
        protected Node(Token token) => Token = token ?? throw new ArgumentNullException(nameof(token));

        public abstract string Descricao { get; }
        public override string ToString() => Descricao;
        public virtual IEnumerable<Node> Filhos => Enumerable.Empty<Node>();
    }
}
