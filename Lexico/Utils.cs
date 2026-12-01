using System.Collections;
using System.Text.RegularExpressions;

namespace Lexico
{
    public partial class Utils
    {
        /// <summary>Lista de Palavras Chaves</summary>
        public static readonly Dictionary<TokenType, string> PalavrasReservadas = new()
        {
            // Palavras reservadas de Componentes
            { TokenType.Pagina, "pagina"  },
            { TokenType.Seccao, "secao" },
            { TokenType.Cartao, "cartao" },
            { TokenType.Botao, "botao" },
            { TokenType.Selo, "selo" },
            // Palavras reservadas de controle
            { TokenType.Se, "se" },
            { TokenType.Senao, "senao" },
            { TokenType.Para, "para" },
            { TokenType.Em, "em"},
            { TokenType.Por, "por"},
            { TokenType.Enquanto, "enquanto" },
            { TokenType.Sendo, "sendo"},
            // Palavras reservadas de operadores lógicos
            { TokenType.Conjucao, "e" },
            { TokenType.Disjuncao, "ou" },
            { TokenType.Negacao, "nao" },
            // Palavra reservada para declaração de dados
            { TokenType.Dados, "dados" }
        };

        public static TokenType GetTokenTypeByLexema(string lexema)
        {
            foreach (KeyValuePair<TokenType, string> par in PalavrasReservadas) 
            {
                if (par.Value == lexema)
                    return par.Key;
            }

            return TokenType.Identificador;
        }

        public static bool IsControle(TokenType tipo) => tipo is 
            TokenType.Se or TokenType.Senao or
            TokenType.Para or TokenType.Em or TokenType.Por or 
            TokenType.Enquanto or TokenType.Sendo;

        public static bool IsComponente(TokenType tipo) => tipo is 
            TokenType.Pagina  or TokenType.Seccao or 
            TokenType.Cartao or TokenType.Botao or TokenType.Selo;

        public static bool IsOperadorLogico(TokenType tipo) => tipo is 
            TokenType.Conjucao or TokenType.Disjuncao or TokenType.Negacao;


        public static TokenType GetOperadorRelacionalByLexema(string lexema) => lexema switch
        {
            "=" => TokenType.Igual,
            "!=" => TokenType.Diferente,
            ">" => TokenType.Maior,
            "<" => TokenType.Menor,
            ">=" => TokenType.MaiorIgual,
            "<=" => TokenType.MenorIgual,
            _ => throw new ErroLexico($"Operador Relacional desconhecido '{lexema}'", 0, 0)
        };

        /// <summary>Expressão regular com grupos nomeados acomplando todas as expressões regulares de cada TokenType</summary>
        [GeneratedRegex(@"
            (?<Comentario> <<<[\s\S]*?>>>|^[ \t]*>[^\r\n]* )
            | (?<TextoLiteral>""[^""\n]*"")
            | (?<NumeroInteiro>[0-9]+)
            | (?<NumeroReal>[0-9]*\.[0-9]+)
            | (?<Booleano> \b(?:v(?:erdadeiro|erdade)? | (f(?:also|alsidade)?)\b) )
            | (?<Identificador> [a-zA-Z_][a-zA-Z0-9_]* (?:-[a-zA-Z0-9_]+)* )
            | (?<OperadorRelacional> !=|>=|<=|==|=|>|< )
            | (?<Incremento> \+\+ )
            | (?<Decremento> -- )
            | (?<AbreConstrutor> [(] )
            | (?<FechaConstrutor> [)] )
            | (?<AbreBloco> [{] )
            | (?<FechaBloco> [}] )
            | (?<AbreTupla> [\[] )
            | (?<FechaTupla> [\]] )
            | (?<Atribuidor>     [:] )
            | (?<Separador> [,] )
            | (?<SeparadorBloco> [;] )
            | (?<Acesso> [.] )
            | (?<QuebraLinha> \r\n|\r|\n )
            | (?<Espaco> \G[ \t]+ )
            | (?<Erro>        . )
        ", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace)]
        public static partial Regex Expressoes();

        public static readonly Dictionary<string, TokenType?> Grupos = new Dictionary<string, TokenType?>
        {
            { "Comentario", TokenType.Comentario },
            { "TextoLiteral", TokenType.TextoLiteral },
            { "NumeroReal", TokenType.NumeroReal },
            { "NumeroInteiro", TokenType.NumeroInteiro },
            { "Booleano", TokenType.Booleano },
            { "Identificador", TokenType.Identificador },
            { "Incremento", TokenType.Incremento },
            { "OperadorRelacional", TokenType.Igual },
            { "AbreConstrutor", TokenType.AbreConstrutor },
            { "FechaConstrutor", TokenType.FechaConstrutor },
            { "AbreBloco", TokenType.AbreBloco },
            { "FechaBloco", TokenType.FechaBloco },
            { "AbreTupla", TokenType.AbreTupla },
            { "FechaTupla", TokenType.FechaTupla },
            { "Atribuidor", TokenType.Atribuidor },
            { "Separador", TokenType.Separador },
            { "SeparadorBloco", TokenType.SeparadorBloco },
            { "Acesso", TokenType.Acesso },
            { "QuebraLinha", TokenType.QuebraLinha },
            { "Espaco", TokenType.Espacos },
            { "Erro", TokenType.Erro }
            //Fim de Arquivo não tem match
        };

        /// <summary>Método utiltário que retorna uma categoria para o token.</summary>
        /// <returns>Uma string com a categoria do token</returns>
        /// <exception cref="ErroLexico">Erro de TokenType sem categoria definida.</exception>
        public static string GetDetalhesByTokenType(TokenType tipo, int linha, int coluna) => tipo switch
        {
            TokenType.Se or TokenType.Senao or TokenType.Para or TokenType.Em or TokenType.Por or TokenType.Enquanto or TokenType.Sendo => "Palavra-chave de Controle",
            TokenType.Pagina or TokenType.Seccao or TokenType.Cartao or TokenType.Botao or TokenType.Selo => "Palavra-chave de Componente",
            TokenType.Conjucao or TokenType.Disjuncao or TokenType.Negacao => "Operador Lógico",
            TokenType.Igual or TokenType.Diferente or TokenType.Maior or TokenType.Menor or TokenType.MaiorIgual or TokenType.MenorIgual => "Operador Relacional",
            TokenType.Dados => "Palavra-chave de Declaração de Dados",
            TokenType.Identificador => "Identificador",
            TokenType.TextoLiteral => "Literal",
            TokenType.NumeroReal => "Número Real",
            TokenType.NumeroInteiro => "Número Inteiro",
            TokenType.Booleano => "Booleano",
            TokenType.AbreConstrutor => "Abre Construtor",
            TokenType.FechaConstrutor => "Símbolo de Encerramento de construtor",
            TokenType.AbreBloco => "Símbolo de Abertura de bloco",
            TokenType.FechaBloco => "Símbolo de Encerramento de bloco",
            TokenType.AbreTupla => "Símbolo de Abertura de tupla",
            TokenType.FechaTupla => "Símbolo de Encerramento de tupla",
            TokenType.Atribuidor => "Símbolo de Atribuidor",
            TokenType.Separador => "Símbolo de Separador",
            TokenType.SeparadorBloco => "Símbolo de Separador de Bloco",
            TokenType.Acesso => "Símbolo de Acesso",
            TokenType.Incremento => "Operador de Incremento",
            TokenType.Decremento => "Operador de Decremento",
            TokenType.Comentario => "Comentário",
            TokenType.FimDeArquivo => "Token de Fim de arquivo",
            TokenType.Erro => "Erro",
            _ => throw new ErroLexico("TokenType sem Categoria definida.", linha, coluna)
        };

        public static string GetNomeByTokenType(TokenType tipo) => GetNomeByTokenType(tipo, 0, 0);
        /// <summary>Método utilitário que retorna o nome do TokenType</summary>
        /// <returns>Uma string com o nome do token.</returns>
        /// <exception cref="Exception">Erro de TokenType sem nome definido.</exception>
        public static string GetNomeByTokenType(TokenType tipo, int linha, int coluna) => tipo switch
        {
            TokenType.Se => "Se",
            TokenType.Senao => "Senao",
            TokenType.Para => "Para",
            TokenType.Em => "Em",
            TokenType.Por => "Por",
            TokenType.Enquanto => "Enquanto",
            TokenType.Sendo => "Sendo",
            TokenType.Igual => "Igual",
            TokenType.Diferente => "Diferente",
            TokenType.Maior => "Maior",
            TokenType.Menor => "Menor",
            TokenType.MaiorIgual => "MaiorIgual",
            TokenType.MenorIgual => "MenorIgual",
            TokenType.Conjucao => "Conjucao",
            TokenType.Disjuncao => "Disjuncao",
            TokenType.Negacao => "Negacao",
            TokenType.Pagina => "Pagina",
            TokenType.Seccao => "Seccao",
            TokenType.Cartao => "Cartao",
            TokenType.Botao => "Botao",
            TokenType.Selo => "Selo",
            TokenType.Dados => "Dados",
            TokenType.Identificador => "Identificador",
            TokenType.TextoLiteral => "Texto",
            TokenType.NumeroInteiro => "NumeroInteiro",
            TokenType.NumeroReal => "NumeroReal",
            TokenType.AbreConstrutor => "AbreConstrutor",
            TokenType.FechaConstrutor => "FechaConstrutor",
            TokenType.AbreBloco => "AbreBloco",
            TokenType.FechaBloco => "FechaBloco",
            TokenType.AbreTupla => "AbreTupla",
            TokenType.FechaTupla => "FechaTupla",
            TokenType.Separador => "Separador",
            TokenType.SeparadorBloco => "SeparadorBloco",
            TokenType.Atribuidor => "Atribuidor",
            TokenType.Acesso => "Acesso",
            TokenType.Booleano => "Booleano",
            TokenType.Incremento => "Incremento",
            TokenType.Decremento => "Decremento",
            TokenType.Comentario => "Comentario",
            TokenType.FimDeArquivo => "FimDeArquivo",
            TokenType.Erro => "Erro",
            _ => throw new ErroLexico("TokenType sem Nome definido.", linha, coluna)
        };
        /// <summary>Método utilitário que retorna um exemplo para o TokenType</summary>
        /// <returns>Uma string com o exemplo do token</returns>
        /// <exception cref="Exception">Erro de TokenType sem exemplo definido.</exception>
        public static string GetExampleByTokenType(TokenType tipo) => tipo switch
        {
            TokenType.Se => "se",
            TokenType.Senao => "senao",
            TokenType.Para => "para",
            TokenType.Em => "em",
            TokenType.Por => "por",
            TokenType.Enquanto => "enquanto",
            TokenType.Sendo => "sendo",
            TokenType.Igual => "= ou ==",
            TokenType.Diferente => "!=",
            TokenType.Maior => ">",
            TokenType.Menor => "<",
            TokenType.MaiorIgual => ">=",
            TokenType.MenorIgual => "<=",
            TokenType.Conjucao => "e",
            TokenType.Disjuncao => "ou",
            TokenType.Negacao => "nao",
            TokenType.Pagina => "pagina",
            TokenType.Seccao => "secao",
            TokenType.Cartao => "cartao",
            TokenType.Botao => "botao",
            TokenType.Selo => "selo",
            TokenType.Dados => "dados",
            TokenType.Identificador => "Controle, _contador, pag-inicial",
            TokenType.TextoLiteral => "\"Alô, mamãe\", \"12345\", \"Hello World\"",
            TokenType.NumeroInteiro => "1, 5, 3",
            TokenType.NumeroReal => "1.0, 2.5, .5",
            TokenType.AbreConstrutor => "(",
            TokenType.FechaConstrutor => ")",
            TokenType.AbreBloco => "{",
            TokenType.FechaBloco => "}",
            TokenType.AbreTupla => "[",
            TokenType.FechaTupla => "]",
            TokenType.Separador => ",",
            TokenType.SeparadorBloco => ";",
            TokenType.Atribuidor => ":",
            TokenType.Acesso => ".",
            TokenType.Booleano => "verdadeiro, falso",
            TokenType.Incremento => "++",
            TokenType.Decremento => "--",
            TokenType.Comentario => "> comentário de linha",
            TokenType.FimDeArquivo => "FimDeArquivo",
            TokenType.Erro => "Erro",
            _ => throw new Exception("TokenType sem Exemplo definido.")
        };
    }
}
