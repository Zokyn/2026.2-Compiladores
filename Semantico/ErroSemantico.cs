namespace Semantico
{
    public class ErroSemantico(string titulo, string mensagem, int linha, int coluna) : Exception
    {
        public string Titulo { get; } = titulo;
        public string Mensagem { get; } = mensagem;
        public int Linha { get; } = linha;
        public int Coluna { get; } = coluna;
    }
}
