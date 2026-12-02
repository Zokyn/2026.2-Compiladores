using Core;
using Sintatico.Nodes;
using System.Drawing;
namespace Semantico
{
    public enum CategoriaSimbolo
    {
        Dado,
        Componente,
        Tupla,
    }
    public class Simbolo
    {
        public string Identificador { get; }
        public string Valor { get; set; }
        public CategoriaSimbolo Categoria { get; }
        public PrimitivoTipo Tipo { get; }
        public int Linha { get; }
        public int Coluna { get; }
        public Dictionary<string, string> Membros { get; } = new Dictionary<string, string>();
        public Simbolo? TipoElemento { get; set; }
        public Simbolo(string identificador, CategoriaSimbolo categoria, PrimitivoTipo tipo, int linha, int coluna)
        {
            Identificador = identificador ?? throw new ArgumentNullException(nameof(identificador));
            Categoria = categoria;
            Tipo = tipo;
            Linha = linha;
            Coluna = coluna;
        }
        public Simbolo(string identificador, CategoriaSimbolo categoria, PrimitivoTipo tipo)
        {
            Identificador = identificador ?? throw new ArgumentNullException(nameof(identificador));
            Categoria = categoria;
            Tipo = tipo;
        }
        public Simbolo(string identificador, Valor valor, CategoriaSimbolo categoria, PrimitivoTipo tipo) 
            : this(identificador, 
                  categoria,
                  tipo, 
                  valor.Linha, 
                  valor.Coluna)
        {
            Valor = valor.Literal?.Valor ?? throw new ArgumentNullException(nameof(valor.Literal));
        }
        public Simbolo(Dado dado)
            : this(dado.Identificador,
                  CategoriaSimbolo.Dado,
                  dado.Tipo ?? throw new ArgumentNullException(nameof(dado.Tipo)), 
                  dado.Linha, 
                  dado.Coluna)
        {
        }
    }
}
