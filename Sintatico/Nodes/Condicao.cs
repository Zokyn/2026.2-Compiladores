using Lexico;

namespace Sintatico.Nodes
{
    public class Condicao(Token token) : Node(token)
    {
        public bool Negada { get; set; } = false;
        public Valor Comparado { get; set; } = null!;
        //Resto da Comparação (opcional): operador (relacional) de comparação e um valor ou vazio
        public TokenType? Operador { get; set; }
        public Valor? Comparativo { get; set; }

        // Mais Condições (opcional): operador lógico que conecta a condição atual com a próxima ou vazio
        public TokenType? ConectorLogico { get; set; }
        public Condicao? Proxima { get; set; }

        public IEnumerable<Node> Membros
        {
            get
            {
                yield return Comparado;
                if (Comparativo != null) 
                    yield return Comparativo;
                if (Proxima != null) 
                    yield return Proxima;
            }
        }
        public override string Descricao => $"<condicao> {(Negada ? "não " : "")} {Comparado}" +
            (Operador != null && Comparativo != null ? $" {Operador} {Comparativo}" : "") +
            (ConectorLogico != null && Proxima != null ? $" {ConectorLogico} {Proxima}" : "");
        public override string ToString() => Descricao;
        public override IEnumerable<Node> Filhos => Membros;
    }
}
