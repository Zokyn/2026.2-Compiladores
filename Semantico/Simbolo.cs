using Core;
using Sintatico.Nodes;
namespace Semantico
{
    public class Simbolo(string identificador, string valor, TiposPrimitivos tipo, int linha, int coluna)
    {
        public string Valor { get; set; } = valor;
        public TiposPrimitivos Tipo { get; } = tipo;
        public string Identificador { get; } = identificador;
        public int Linha { get; } = linha;
        public int Coluna { get; } = coluna;
        public Simbolo(string identificador, Valor valor, TiposPrimitivos tipo) 
            : this(identificador, 
                  valor.Literal?.Valor ?? throw new ArgumentNullException(nameof(valor.Literal)), 
                  tipo, 
                  valor.Linha, 
                  valor.Coluna)
        {
        }
        public Simbolo(Dado dado)
            : this (dado.Identificador, 
                  dado.Valor ?? throw new ArgumentNullException(nameof(dado.Valor)), 
                  dado.Tipo ?? throw new ArgumentNullException(nameof(dado.Tipo)), 
                  dado.Linha, 
                  dado.Coluna)
        {
        }
        public Simbolo(Declaracao declaracao)
            : this (declaracao.Identificador, 
                  declaracao.Valor ?? throw new ArgumentNullException(nameof(declaracao.Valor)), 
                  declaracao.Tipo ?? throw new ArgumentNullException(nameof(declaracao.Tipo)), 
                  declaracao.Linha, 
                  declaracao.Coluna)
        {
        }
    }
}
