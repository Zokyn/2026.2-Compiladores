using Lexico;
using Sintatico;
using Sintatico.Nodes;

namespace Semantico
{
    public class TypeChecker 
    {
        private Node? _noAtual = null;
        public List<Simbolo> Simbolos { get; } = new List<Simbolo>();
        public List<ErroSemantico> Erros { get; } = new List<ErroSemantico>();
        public void Analisar(Documento documento)
        {
            // Lê o no raiz da árvore 
            LerDeclaracoes(documento);
            ListaErros();
            ListaSimbolos();
        }
        public void LerDeclaracoes(Documento documento)
        {
            // REGRA DA DECLARA: O primeiro filho deve ser as declarações
            foreach (Node filho in documento.Filhos)
            {

                // REGRA XX1: O documento deve se inicar com o bloco de declarações.
                //if (filho is not Declaracoes) Erros.Add(new ErroSemantico("Primeiro nó deve ser uma declaração", "O primeiro nó do documento deve ser restrito às declarações.", filho.Linha, filho.Coluna));

                Declaracoes? declaracoes = filho as Declaracoes;

                if (declaracoes is null || declaracoes.ListaDeclaracao.Count <= 0) return;

                foreach (Declaracao declaracao in declaracoes.ListaDeclaracao)
                {
                    _noAtual = declaracao.Definicao;
                    switch (_noAtual)
                    {
                        case ConjuntoDado conjunto:
                            break;
                        case Construtor construtor:
                            break;
                        case Valor valor:

                            _noAtual = valor;
                            // Valor literal, não possui identificador 
                            if (valor.Construtor != null)
                            {
                                Erros.Add(new ErroSemantico("Declaração não pode ser construtor", $"A declaração '{declaracao.Descricao}' não pode ser um construtor.", valor.Linha, valor.Coluna));
                                break;
                            }
                            if (valor.Acesso != null)
                            {
                                Erros.Add(new ErroSemantico("Declaração não poder ser acesso", $"A declaração '{declaracao.Descricao}' não pode ser um acesso.", valor.Linha, valor.Coluna));
                                break;
                            }
                            if (valor.Construtor == null && valor.Acesso == null && valor.Conteudo == null)
                            {
                                Erros.Add(new ErroSemantico("Declaracao não possui conteúdo", $"A declaração '{declaracao.Descricao}' não possui um conteúdo válido.", valor.Linha, valor.Coluna));
                                break;
                            }

                            try 
                            {
                                var tipo = Utils.GetPrimitivoFromLiteral(valor.Conteudo!);
                                Simbolos.Add(
                                    new Simbolo(declaracao.Identificador, valor.Descricao, Primitivo.Texto, valor.Linha, valor.Coluna));
                                break;
                            }
                            catch (ErroSemantico e)
                            {
                                Erros.Add(new ErroSemantico("Declaração não possui um tipo válido", $"A declaração '{declaracao.Descricao}' não possui um tipo válido: {e.Titulo}", valor.Linha, valor.Coluna));
                                break;
                            }

                    }
                }
            }
        }
        
        private void ListaErros()
        {
            foreach (ErroSemantico erro in Erros)
            {
                Console.WriteLine($"Erro Semântico: {erro.Titulo} - {erro.Mensagem} (Linha: {erro.Linha}, Coluna: {erro.Coluna})");
            }
        }
        
        private void ListaSimbolos()
        {
            foreach (Simbolo simbol in Simbolos)
            {
                Console.WriteLine(simbol.Identificador + " : " + simbol.Tipo);
            }
        }


    }

    public class Simbolo(string identificador, string valor, Primitivo tipo, int linha, int coluna)
    {
        public string Identificador { get; } = identificador;
        public string Valor { get; set; } = valor;
        public Primitivo Tipo { get; } = tipo;
        public int Linha { get; } = linha;
        public int Coluna { get; } = coluna;
    }
    public enum Primitivo
    {
        Texto,
        Inteiro,
        Real,
        Booleano,
        Componente,
        ErroSemantico
    }
}
