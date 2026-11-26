using Core;
using Sintatico.Nodes;
namespace Semantico
{
    public class Simbolo(string identificador, string valor, TiposPrimitivos tipo, int linha, int coluna)
    {
        public string Identificador { get; } = identificador;
        public string Valor { get; set; } = valor;
        public TiposPrimitivos Tipo { get; } = tipo;
        public int Linha { get; } = linha;
        public int Coluna { get; } = coluna;
        public Simbolo(string identificador, Valor valor, TiposPrimitivos tipo) 
            : this(identificador, valor.Conteudo?.Valor ?? throw new ArgumentNullException(nameof(valor.Conteudo)), tipo, valor.Linha, valor.Coluna)
        {
        }
    }
}
