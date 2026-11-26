using Core;
using Lexico;
namespace Sintatico.Nodes
{
    public class Declaracoes(Token token) : Node(token)
    {
        public List<Declaracao> ListaDeclaracao { get; set; } = [];
        public override string Descricao => $"<declaracoes> dados";
        public override IEnumerable<Node> Filhos => ListaDeclaracao;

    }
    public class Declaracao(Token token, string identificador) : Node(token)
    {
        public string? Valor { get; set; } = null; 
        public TiposPrimitivos? Tipo { get; set; } = null;
        public string Identificador { get; set; } = identificador;
        public Node Definicao { get; set; } = new Invalido(token);
        public override string Descricao => $"<declaracao> {Identificador}";
        public override IEnumerable<Node> Filhos => [Definicao];
    }
}
