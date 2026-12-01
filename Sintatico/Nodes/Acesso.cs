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
}
