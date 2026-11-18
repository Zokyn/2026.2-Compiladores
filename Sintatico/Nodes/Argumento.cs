using Lexico;

namespace Sintatico.Nodes
{
    //<argumento> ::= IDENTIFICADOR <resto_argumento> | <literal> 
    // <resto_argumento> ::= ATRIBUIDOR <valor> | <construtor> | <mais_acesso>
    public class Argumento(Token token) : Node(token)
    {
        public string Nome { get; set; } = "";
        public virtual List<Node> Resto { get; set; } = new();
        public override IEnumerable<Node> Filhos => Resto;
        public override string Descricao => 
            string.IsNullOrEmpty(Nome) ? "<argumento>" : $"<argumento> {Nome}";
    }
    public class ArgumentoLiteral(Token token, Literal literal) : Argumento(token)
    {
        public override List<Node> Resto { get; set; } = [literal];
        public override string Descricao => $"<literal> {literal.Valor}";
    }
    
}
