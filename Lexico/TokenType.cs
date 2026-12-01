using System.ComponentModel;

namespace Lexico
{
    public enum TokenType
    {
        // Controles de Fluxo
        /// <summary>
        /// Palavra-Chave de Controle Condicional Se (if).
        /// </summary>
        [Description("Palavra-Chave de Condicional Se")]
        Se,
        /// <summary>
        /// "Palavra-Chave de Condicional Senao.
        /// </summary>
        [Description("Palavra-Chave de Condicional Senao")]
        Senao,
        /// <summary>
        /// Palavra-Chave de Condicional Para.
        /// </summary>
        [Description("Palavra-Chave de Condicional Para")]
        Para,
        /// <summary>
        /// Palavra-Chave de Condicional Em".
        /// </summary>
        [Description("Palavra-Chave de Condicional Em")]
        Em,
        /// <summary>
        /// Palavra-Chave de Condicional Por.
        /// </summary>
        [Description("Palavra-Chave de Condicional Por")]
        Por,
        /// <summary>
        /// Palavra-Chave de Condicional Enquanto.
        /// </summary>
        [Description("Palavra-Chave de Condicional Enquanto")]
        Enquanto,
        /// <summary>
        /// Palavra-Chave de Condicional Sendo.
        /// </summary>
        [Description("Palavra-Chave de Condicional Sendo")]
        Sendo,
        // Operadores Relacionais
        /// <summary>
        /// Símbolo de Operador Relacional Igual (=).
        /// </summary>
        [Description("Símbolo de Operador Relacional Igual")]
        Igual,
        /// <summary>
        /// Símbolo de Operador Relacional Diferente (!=).
        /// </summary>
        [Description("Símbolo de Operador Relacional Diferente")]
        Diferente,
        /// <summary>
        /// Símbolo de Operador Relacional Maior Que (>).
        /// </summary>
        [Description("Símbolo de Operador Relacional Maior Que")]
        Maior,
        /// <summary>
        /// Símbolo de Operador Relacional Menor Que (<)
        /// </summary>
        [Description("Símbolo de Operador Relacional Menor Que")]
        Menor,
        /// <summary>
        /// Símbolo de Operador Relacional Maior ou Igual Que
        /// </summary>
        [Description("Símbolo de Operador Relacional Maior ou Igual Que")]
        MaiorIgual,
        /// <summary>
        /// Símbolo de Operador Relacional Menor ou Igual Que
        /// </summary>
        [Description("Símbolo de Operador Relacional Menor ou Igual Que")]
        MenorIgual,
        // Operadores Lógicos
        /// <summary>
        /// Palavra-Chave de Controle Lógico de Conjução (AND ou &&). ex: e.
        /// </summary>
        [Description("Palavra-Chave de Conjução")] 
        Conjucao, 
        /// <summary>
        /// Palavra-Chave de Controle Lógico de Disjunção (OR ou ||). ex: ou
        /// </summary>
        [Description("Palavra-Chave de Disjunção")]
        Disjuncao, // Disjunção inclusiva
        /// <summary>
        /// Palavra-Chave de Controle Lógico de Negação (NOT ou !). ex: nao
        /// </summary>
        [Description("Palavra-Chave de Negação")]
        Negacao,
        // Booleanos
        /// <summary>
        /// Palavra-Chave de booleano, podendo ser variações entre v, verdadeiro, verdade, f, falso, falsidade
        /// </summary>
        [Description("Palavra-Chave de Booleano")]
        Booleano,
        // Passos de Iterações
        /// <summary>
        /// Símbolo de incremento, representado por ++.
        /// </summary>
        [Description("Incremento")]
        Incremento,
        /// <summary>
        /// Símbolo de decremento, representado por --.
        /// </summary>
        [Description("Decremento")]
        Decremento,
        // Componentes
        /// <summary>
        /// Palavra-Chave de Componente Página
        /// </summary>
        [Description("Palavra-Chave de Componente Página")]
        Pagina,
        /// <summary>
        /// Palavra-Chave de Componente Seção
        /// </summary>
        [Description("Palavra-Chave de Componente Seção")]
        Seccao,
        /// <summary>
        /// Palavra-Chave de Componente Cartão
        /// </summary>
        [Description("Palavra-Chave de Componente Cartão")]
        Cartao,
        /// <summary>
        /// Palavra-Chave de Componente Botão
        /// </summary>
        [Description("Palavra-Chave de Componente Botão")]
        Botao,
        /// <summary>
        /// Palavra-Chave de Componente Selo
        /// </summary>
        [Description("Palavra-Chave de Componente Selo")]
        Selo,
        // Dados
        /// <summary>
        /// Palavra-Chave de Dados. ex: dados.
        /// </summary>
        [Description("Palavra-Chave Dados")]
        Dados,
        // Identificador
        /// <summary>
        /// Identificadores, nomes usados para referenciar componentes, 
        /// controles e dados. ex: nome, idade, endereco, telefone, email, etc.
        /// </summary>
        [Description("Identificador")]
        Identificador,  // controle, componente e dados
        // Texto
        /// <summary>
        /// Uma cadeia de texto literal, delimitado por aspas duplas.
        /// ex: "Alô, mamãe", "Hello World", "Hi"
        /// </summary>
        [Description("Texto Literal")]
        TextoLiteral,
        // Números
        /// <summary>
        /// Um número real, podendo ser inteiro ou decimal, com ponto como 
        /// separador decimal. ex: 1.05, .5, 0.0, ...
        /// </summary>
        [Description("Numero Real")]
        NumeroReal,
        /// <summary>
        /// Um número inteiro. 
        /// ex: 1, 2, 0, -1, -2, ...
        /// </summary>
        [Description("Numero Inteiro")]
        NumeroInteiro,
        // Delimitadores
        // de Construtor
        /// <summary>
        /// Símbolo de abertura de bloco construtor, representado por (.
        /// </summary>
        [Description("Abre Construtor")]
        AbreConstrutor,
        /// <summary>
        /// Símbolo de fechamento de bloco construtor, representado por ).
        /// </summary>
        [Description("Fecha Construtor")]
        FechaConstrutor,
        // de Bloco de Componentes
        /// <summary>
        /// Símbolo de abertura de bloco de componente, representado por {.
        /// </summary>
        [Description("Abre Bloco")]
        AbreBloco,
        /// <summary>
        /// Símbolo de fechamento de bloco de componente, representado por }.
        /// </summary>
        [Description("Fecha Bloco")]
        FechaBloco,
        // de Tupla (listas, arrays, n-arrays)
        /// <summary>
        /// Símbolo de abertura de tupla, representado por [.
        /// </summary>
        [Description("Abre Tupla")]
        AbreTupla,
        /// <summary>
        /// Símbolo de fechamneto de tupla, representado por ].
        /// </summary>
        [Description("Fecha Tupla")]
        FechaTupla,
        // Símbolos
        /// <summary>
        /// Símbolo de atribuição, representado por :.
        /// </summary>
        [Description("Símbolo Atribuidor")]
        Atribuidor,
        /// <summary>
        /// Símbolo de separação de itens, representado por ,.
        /// </summary>
        [Description("Separador de Itens")]
        Separador,
        /// <summary>
        /// Símbolo de separação de blocos, representado por ;.
        /// </summary>
        [Description("Separador de Bloco")]
        SeparadorBloco,
        /// <summary>
        /// Símbolo de acesso a membros de um componente, representado por ..
        /// </summary>
        [Description("Símbolo de Acesso")]
        Acesso,
        // Espaços vazios
        /// <summary>
        /// Especificamente o demarcador de quebra de linha.
        /// </summary>
        [Description("Quebra de Linha")]
        QuebraLinha,
        /// <summary>
        /// Espaços, tabulação, nova linha, retorno de carro e espaço em branco. Lidos como \t, e múltiplos ' '.
        /// </summary>
        [Description("Espaços")]
        Espacos,
        // Auxiliares de Compilação
        /// <summary>
        /// Símbolo demarcador de Fim de Arquivo. Não possui representação no código-fonte, uma vez que é gerado
        /// pelo analisador léxico e inserido no final da lista de tokens. Demarca o final do arquivo-fonte.
        /// </summary>
        [Description("FimDeArquivo")]
        FimDeArquivo,
        /// <summary>
        /// Símbolo inicial de comentário, representado por >. O comentário é encerrado pelo final da linha, 
        /// ou seja, pelo caractere de nova linha \n ou delimitado por <<< >>> para comentários multilinhas. 
        /// </summary>
        [Description("Comentários")]
        Comentario,
        /// <summary>
        /// Denotador de erro. Usado apenas para debug do analisador léxico e levantamento de exceções.
        /// </summary>
        [Description("Erro")]
        Erro,
    }
    
}
