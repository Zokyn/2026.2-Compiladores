using Lexico;

namespace Sintatico.Nodes
{

    public class Valor(Token token) : Node(token)
    {
        public Literal? Conteudo { get; set; } = new Literal(token) ?? null;
        public Acesso Acesso { get; set; } = new(token);
        public Construtor? Construtor { get; set; } = null;
        public override string Descricao => Conteudo != null ? $"<valor> {Conteudo.Descricao}" :
            ((Construtor != null ? $"{Construtor.Descricao}" : "") +
            ((Acesso != null) ? $"{Acesso.Descricao}" : "")) +
             $"<valor> {Conteudo}:";
    }
}