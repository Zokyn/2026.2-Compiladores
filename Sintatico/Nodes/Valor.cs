using Lexico;

namespace Sintatico.Nodes
{

    public class Valor(Token token) : Node(token)
    {
        public Literal? Literal { get; set; }
        public Acesso? Acesso { get; set; }
        public Construtor? Construtor { get; set; }
        public override string Descricao =>
            Literal != null ? $"<valor> {Literal.Descricao}" :
            Construtor != null ? $"<valor> {Construtor.Descricao}" :
            Acesso != null ? $"<valor> {Acesso.Descricao}" :
            "<valor>";
        public override string ToString() => Descricao;
    }
}