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
    }
}
