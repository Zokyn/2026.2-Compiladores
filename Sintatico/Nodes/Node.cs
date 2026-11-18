using Lexico;

namespace Sintatico.Nodes
{
    public abstract class Node
    {
        public int Linha { get; set; }
        public int Coluna { get; set; }
        public Token Token { get; }

        protected Node(Token token)
        {
            Linha = token?.Linha ?? 0;
            Coluna = token?.Coluna ?? 0;
            Token = token ?? throw new ArgumentNullException(nameof(token));
        }
        protected Node(int linha, int coluna, Token token)
        {
            Linha = linha;
            Coluna = coluna;
            Token = token;
        } 

        public abstract string Descricao { get; }
        public override string ToString() => Descricao;
        public virtual IEnumerable<Node> Filhos => Enumerable.Empty<Node>();
    }
}
