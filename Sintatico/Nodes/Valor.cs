using Lexico;

namespace Sintatico.Nodes
{

    public class Valor(Token token) : Node(token)
    {
        public Literal? Conteudo { get; set; }
        public Acesso? Acesso { get; set; }
        public Construtor? Construtor { get; set; }
        public override string Descricao =>
            Conteudo != null ? $"<valor> {Conteudo.Descricao}" :
            Construtor != null ? $"<valor> {Construtor.Descricao}" :
            Acesso != null ? $"<valor> {Acesso.Descricao}" :
            "<valor>";
    }
}