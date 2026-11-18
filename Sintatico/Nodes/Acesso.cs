using Lexico;

namespace Sintatico.Nodes
{
    /* 
     * <acesso>                    ::= IDENTIFICADOR <mais_acesso> 
     * <mais_acesso>               ::= <sufixo> <mais_acesso> | ε
     * <sufixo>                    ::= <sufixo_membro> | <sufixo_indice>
     * <sufixo_membro>             ::= ACESSO IDENTIFICADOR
     * <sufixo_indice>             ::= ABRE_TUPLA NUMERO_INTEIRO FECHA_TUPLA
     */ //Ex.: aluno.livros[0]
    // Ex.: aluno
    public class Acesso : Node
    {
        public string Identificador { get; set; } = "";
        public List<Sufixo> Sufixos { get; } = new();
        public Acesso(Token token) 
            : base(token) { }
        public override string Descricao => $"<acesso>: {Identificador}";
    }
    public abstract class Sufixo(Token token)  : Node(token)
    {
        public abstract string Texto { get; }
    }

    // Ex.: ".livros"
    public class SufixoMembro(Token token, string membro) : Sufixo(token)
    {
        public string Membro { get;} = membro;

        public override string Texto => $".{Membro}";
        public override string Descricao => $"<sufixo_membro>: {Texto}";
    }
    // Ex.: "[1]"

    public class SufixoIndice(Token token, int indice) : Sufixo(token)
    {
        public int Indice { get; } = indice;
        public override string Texto => $"[{Indice}]";
        public override string Descricao => $"<sufixo_indice>: {Texto}";
    }
}
