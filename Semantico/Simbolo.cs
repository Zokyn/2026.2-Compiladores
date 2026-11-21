using Sintatico.Nodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    public enum TiposPrimitivos
    {
        Texto,
        Inteiro,
        Real,
        Booleano,
        Componente,
        ErroSemantico
    }
}
