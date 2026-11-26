using Lexico;
namespace Sintatico.Nodes
{
    // <itens_dados> ::= <item_dado> <mais_itens>
    // <mais_itens> ::= SEPARADOR <item_dado> <mais_itens> | <vazio>
    // <resto_item_dado> ::= ATRIBUIDOR <valor> | <construtor> | <mais_acesso>
    // <item_dado> ::= IDENTIFICADOR <resto_item_dado> | <literal>
    public class Dado(Token token, string identificador) : Node(token)
    {
        public Node Resto { get; set; } = new Invalido(token); // Atribuicao | Construtor | MaisAcesso
        public string Identificador { get; set; } = identificador;
        public override string Descricao => $"<item_dado> {Identificador}";
        public override IEnumerable<Node> Filhos => [Resto];

    }
}
