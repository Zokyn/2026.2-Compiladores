using Lexico;

namespace Sintatico.Nodes
{
    public abstract class Sufixo(Token token) : Node(token)
    {
        public abstract string Texto { get; }
    }

    // Ex.: ".livros"
    public class SufixoMembro(Token token, string membro) : Sufixo(token)
    {
        public string Membro { get; } = membro;

        public override string Texto => $".{Membro}";
        public override string Descricao => $"<sufixo_membro> {Texto}";
    }
    // Ex.: "[1]"

    public class SufixoIndice(Token token, string indice, bool isVariavel = false) : Sufixo(token)
    {
        public string Indice { get; } = indice;
        public bool IsVariavel { get; } = isVariavel;
        public override string Texto => $"[{Indice}]";
        public override string Descricao => $"<sufixo_indice> {Texto}";
    }
}
