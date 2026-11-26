using Lexico;

namespace Sintatico.Nodes
{
    public class Argumento(Token token) : Node(token)
    {
        public string Nome { get; set; } = "";
        public string? Valor { get; set; } = null;
        public virtual List<Node> Resto { get; set; } = new();
        public override IEnumerable<Node> Filhos => Resto;
        public override string Descricao => 
            string.IsNullOrEmpty(Nome) ? "<argumento>" : $"<argumento> {Nome}";
    }
    public class ArgumentoLiteral(Token token) : Argumento(token)
    {
        public Literal Literal { get; set; } = new(token);
        public override IEnumerable<Node> Filhos => [Literal];
    }
}
