using Lexico;
using Sintatico.Nodes;

namespace Sintatico
{
    public class Condicional(Token token) : Node(token)
    {
        public Condicao Teste { get; set; } = null!;
        public List<Node> BlocoSe { get; } = new();
        public List<Node>? BlocoSenao { get; set; }

        public override string Descricao => BlocoSenao != null 
            ? $"<condicional> se {Teste} senão {string.Join(" ", BlocoSenao)}"
            : $"<condicional> se {Teste} {string.Join(" ", BlocoSe)}";
        public override string ToString() => Descricao;

        public IEnumerable<Node> Blocos
        {
            get
            {
                yield return Teste;
                foreach(var bloco in BlocoSe) 
                    yield return bloco;

                if (BlocoSenao != null) 
                    foreach(var bloco in BlocoSenao) 
                        yield return bloco;
            }
        }
        public override IEnumerable<Node> Filhos => Blocos;
    }
}
