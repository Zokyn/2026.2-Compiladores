using Lexico;
using Sintatico.Nodes;

namespace Sintatico
{
    /// <summary>
    /// Analisador sintático descendente recursivo. Cada não-terminal de
    /// docs/regras-de-producao.bnf corresponde a um método deste parser.
    /// </summary>
    public class Parser
    {
        private readonly List<Token> _tokens;
        private int _posicao;
        private readonly ResultadoParser _resultado = new();
        /// <summary>
        /// Modo pânico: depois de um erro, os erros seguintes não são registrados
        /// até que um token esperado seja consumido, evitando erros em cascata.
        /// </summary>
        private bool _emPanico;
        private bool FimDeTokens => _posicao >= _tokens.Count;

        private Token TokenAtual =>
            FimDeTokens ? _tokens[^1] : _tokens[_posicao];
        public Parser(IEnumerable<Token> tokens)
        {
            _tokens = tokens.Where(t => t.Tipo != TokenType.Espacos 
                                    && t.Tipo != TokenType.Comentario).ToList();
        }
        public ResultadoParser Parse()
        {
            _resultado.Arvore = Documento();
            return _resultado;
        }

        #region Documento
        // <documento>   ::= <declaracoes> <componente> FIM_DE_ARQUIVO
        private Documento Documento()
        {
            var documento = Posicionar(new Documento(TokenAtual), TokenAtual);

            var declaracoes = Declaracoes();
            if (declaracoes != null)
                documento.Corpo.Add(declaracoes);
            if (_emPanico) AvancarAte(TokenType.Dados, TokenType.Pagina,
                TokenType.Seccao, TokenType.Cartao, TokenType.Botao, TokenType.Selo);

            documento.Corpo.Add(Componente());

            if (!Verificar(TokenType.FimDeArquivo))
                RegistrarErro("Fim de Arquivo não encontrado.", $"Esperado fim de arquivo após o componente raiz, mas encontrado {Descrever(TokenAtual)}");

            return documento;
        }

        #region Dados
        // <declaracoes> ::= <declaracao> <declaracoes> | ε 
        private Declaracoes? Declaracoes()
        {
            if (!Verificar(TokenType.Dados)) return null;

            var token = AvancarToken();
            Declaracoes declaracoes = Posicionar(new Declaracoes(token), token);
            declaracoes.ListaDeclaracao.Add(Declaracao());

            while (Verificar(TokenType.Dados))
            {
                AvancarToken();
                declaracoes.ListaDeclaracao.Add(Declaracao());
            }

            return declaracoes;
        }
        #region Declaracao
        // <declaracao>     ::= DADOS IDENTIFICADOR <dado> | ε
        private Declaracao Declaracao()
        {
            var token = Consumir(TokenType.Identificador, "identificador da declaração");
            var declaracao = new Declaracao(token, token.Valor);

            // O identificador da declaração já foi consumido. O que segue é o corpo.
            if (Verificar(TokenType.Atribuidor))
            {
                AvancarToken();
                declaracao.Definicao = Valor();
            }
            else if (Verificar(TokenType.AbreTupla))
            {
                declaracao.Definicao = ConjuntoDado();
            }
            else if (Verificar(TokenType.AbreConstrutor))
            {
                declaracao.Definicao = Construtor();
            }
            else
            {
                RegistrarErro("Declaração de dado inválida",
                    $"Esperado ':', conjunto ou construtor após '{token.Valor}', mas encontrado {Descrever(TokenAtual)}",
                    token);
            }

            return declaracao;
        }
        #endregion
        #region Dado
        // <dado> ::= ATRIBUIDOR <valor> | <conjunto_dado> | <construtor>
        private Dado Dado()
        {
            var token = Consumir(TokenType.Identificador, "item de dados");
            var identificador = token.Valor;
            var item = new Dado(token, identificador);

            if (Verificar(TokenType.Atribuidor))
            {
                AvancarToken();
                item.Resto = Posicionar(Valor(), TokenAtual);
            }
            else if (Verificar(TokenType.AbreTupla))
            {
                item.Resto = Posicionar(ConjuntoDado(), token);
            }
            else if (Verificar(TokenType.AbreConstrutor))
            {
                item.Resto = Posicionar(Construtor(), token);
            }
            else
            {
                RegistrarErro("Declaração de dado inválida", $"${identificador} não possui estrutura.\n Esperado um valor, conjunto de dados ou construtor, mas encontrado {Descrever(TokenAtual)}", token);
            }

            return item;
        }
        /*
         * <conjunto_dado>              ::= ABRE_TUPLA <itens_dados> FECHA_TUPLA
         * <itens_dados>                ::= <item_dado> <mais_itens>
         * <mais_itens>                ::= SEPARADOR <item_dado> <mais_itens> | ε
         * <item_dado>                 ::= IDENTIFICADOR <resto_item_dado> | <literal>
         */
        private ConjuntoDado ConjuntoDado()
        {
            var token = Consumir(TokenType.AbreTupla, "bloco de dados");
            var conjunto = Posicionar(new ConjuntoDado(token), token);

            while (!Verificar(TokenType.FechaTupla) && !Verificar(TokenType.FimDeArquivo))
            {
                int inicio = _posicao;

                if (Verificar(TokenType.Identificador))
                    conjunto.Itens.Add(Dado());
                else
                    RegistrarErro("Esperado item de dados", $"Esperado item de dados (identificador), mas encontrado {Descrever(TokenAtual)}");

                if (Verificar(TokenType.Separador)) AvancarToken();
                if (_posicao == inicio) Descartar();
            }

            Consumir(TokenType.FechaTupla, "bloco de dados");
            return conjunto;
        }

        #endregion
        #region Construtor
        // <bloco_construtor> ::= ABRE_CONSTRUTOR <argumentos> FECHA_CONSTRUTOR
        private Construtor Construtor()
        {
            Token origem = Consumir(TokenType.AbreConstrutor, "construtor");

            return Construtor(origem);
        }

        private Construtor Construtor(Token origem)
        {
            var construtor = Posicionar(new Construtor(origem), origem);
            if (!Verificar(TokenType.FechaConstrutor))
            {
                var argumento = Argumento();
                construtor.Argumentos.Add(argumento);
                while (Verificar(TokenType.Separador))
                {
                    Consumir(TokenType.Separador, "Separador de Argumenttos");
                    var maisArgumento = Argumento();
                    construtor.Argumentos.Add(maisArgumento);
                }
            }

            ConsumirFechamento(TokenType.FechaConstrutor, "construtor");
            return construtor;
        }
        #endregion
        #endregion
        /// <summary>
        /// Verifica se o Token Type é um literal, sendo ele um dentre esses: 
        /// <see cref="TokenType.TextoLiteral"/>, <see cref="TokenType.NumeroInteiro"/>, 
        /// <see cref="TokenType.NumeroReal"/> e <see cref="TokenType.Booleano"/>
        /// </summary>
        /// <param name="tipo">Tipo a ser verficado</param>
        /// <returns>Retorna true se for um literal (um dos TokenTypes descritos).</returns>
        private static bool IsLiteral(TokenType tipo) =>
           tipo is TokenType.TextoLiteral or TokenType.NumeroInteiro
               or TokenType.NumeroReal or TokenType.Booleano;
        #region Argumento
        // <argumento>                 ::= <literal> | IDENTIFICADOR <resto_argumento> 
        //<mais_argumentos>           ::= SEPARADOR<argumento> <mais_argumentos> | ε
        //<resto_argumento>           ::= ATRIBUIDOR<valor> | <construtor> | <mais_acesso>
        private Argumento Argumento()
        {
            // argumentos literais
            if (IsLiteral(TokenAtual.Tipo))
            {
                var literal = Consumir(TokenAtual.Tipo);
                return Posicionar(new ArgumentoLiteral(literal), literal);
            }
                
            var identificador = Consumir(TokenType.Identificador, "argumento");

            // argumentos posicionais que são um identificador
            if (!Verificar(TokenType.Atribuidor)) return new Argumento(identificador);
            
            // argumentos nomeados que podem ser <valor> | <identificador> | <acesso>
            Consumir(TokenType.Atribuidor, "atribuidor de argumento nomeado");
            var argumento = new Argumento(identificador)
            {
                Nome = identificador.Lexema
            };

            var restoArgumento = RestoArgumento(argumento);

            return restoArgumento;
        }
        private Argumento RestoArgumento(Argumento argumento)
        {
            if (TokenAtual.Tipo == TokenType.Atribuidor)
            {
                // aluno: "João" — argumento com nome. O nome já está no token do argumento.
                AvancarToken();
                argumento.Valor = TokenAtual.Valor; // <resto_valor> ::= <construtor> | <mais_acesso> 
            }
            else if (TokenAtual.Tipo == TokenType.AbreConstrutor)
            {
                // aluno(nome: "João") — construtor de dado. O nome já está no token do argumento.
                argumento.Resto.Add(Construtor());
                return argumento;
            }
            
            // pag-loja | item.nome | lista[1]
            // O identificador já foi consumido e é o nome do argumento; esse valor é usado como placeholder
            argumento.Valor ??= argumento.Nome;
            argumento.Resto.Add(Valor());

            return argumento;
        }

        #endregion

        #region Componente
        // <componente>                ::= COMPONENTE <nome_componente> <bloco_construtor> <bloco_componente_opcional>
        // <nome_componente>           ::= IDENTIFICADOR | ε
        // <bloco_componente_opcional> ::= <bloco_componente> | ε
        private Componente Componente()
        {
            var token = ConsumirComponente("componente");
            var componente = Posicionar(new Componente(token) { Tipo = token.Valor }, token);

            if (Verificar(TokenType.Identificador))
                componente.Nome = AvancarToken().Valor;

            componente.Construtor = Construtor();

            if (Verificar(TokenType.AbreBloco))
                BlocoComponente(componente.Corpo);

            return componente;
        }

        // <bloco_componente>   ::= ABRE_BLOCO <conteudo> FECHA_BLOCO
        // <conteudo>           ::= <elemento> <separador_opcional> <conteudo> | ε
        // <separador_opcional> ::= SEPARADOR | ε
        private void BlocoComponente(List<Node> corpo)
        {
            Consumir(TokenType.AbreBloco, "bloco de componente");

            while (!Verificar(TokenType.FechaBloco) && !Verificar(TokenType.FimDeArquivo))
            {
                int inicio = _posicao;

                var elemento = Elemento();
                if (elemento != null) corpo.Add(elemento);

                if (Verificar(TokenType.Separador)) AvancarToken();
                if (_posicao == inicio) Descartar();
            }

            Consumir(TokenType.FechaBloco, "bloco de componente");
        }
        #region Elemento
        // <elemento> ::= <componente> | <iteracao> | <condicional>
        private Node? Elemento()
        {
            if (VerificarComponente()) return Componente();
            if (Verificar(TokenType.Se)) return Condicional();
            if (TokenAtual.Tipo is TokenType.Para or TokenType.Por or TokenType.Enquanto) return Iteracao();

            RegistrarErro("Elemento incorrento.", $"Esperado componente ou controle " +
                $"mas encontrado {Descrever(TokenAtual)}");
            return null;
        }

        #region Condicional
        private Condicional Condicional()
        {
            var tokenSe = Consumir(TokenType.Se, "condicional 'se'");
            var condicional = Posicionar(new Condicional(tokenSe), tokenSe);

            condicional.Teste = Condicao();
            BlocoComponente(condicional.BlocoSe);

            if (Verificar(TokenType.Senao))
            {
                AvancarToken();
                condicional.BlocoSenao = new List<Node>();
                BlocoComponente(condicional.BlocoSenao);
            }

            return condicional;
        }

        #region Condicao
        private Condicao Condicao()
        {
            var tokenInicio = TokenAtual;
            bool negada = false;

            if (Verificar(TokenType.Negacao))
            {
                negada = true;
                AvancarToken();
            }

            var comparado = Valor();
            var condicao = Posicionar(new Condicao(tokenInicio) 
            { 
                Negada = negada, 
                Comparado = comparado
            }, tokenInicio);

            if (IsOperadorRelacional(TokenAtual.Tipo))
            {
                var tokenOperador = AvancarToken();
                condicao.Token = tokenOperador;
                condicao.Operador = tokenOperador.Tipo;
                condicao.Comparativo = Valor();
            }

            if (TokenAtual.Tipo is TokenType.Conjucao or TokenType.Disjuncao)
            {
                // token de conector lógico "e" ou "ou" agregando nova condicao
                var tokenConector = AvancarToken();
                condicao.ConectorLogico = tokenConector.Tipo;
                condicao.Proxima = Condicao();
            }

            return condicao;
        }
        #endregion
        private bool IsOperadorRelacional(TokenType tipo) => tipo is 
            TokenType.Igual or TokenType.Diferente or TokenType.Maior or 
            TokenType.MaiorIgual or TokenType.Menor or TokenType.MenorIgual;

        #endregion

        #region Iteracao
        private Node Iteracao()
        {
            return TokenAtual.Tipo switch
            {
                TokenType.Para => IteracaoPara(),
                TokenType.Por => IteracaoPor(),
                TokenType.Enquanto => IteracaoEnquanto(),
                _ => throw new InvalidOperationException($"Token de iteração inesperado: {TokenAtual.Tipo}")
            };
        }

        #region IteracaoPara
        private IteracaoPara IteracaoPara()
        {
            // Token inicial do bloco de iteração 'para': para
            Token para = Consumir(TokenType.Para, "bloco de Iteração 'para'");
            Token iterador = Consumir(TokenType.Identificador, "variável iteradora do bloco de iteração 'para'");
            Consumir(TokenType.Em, "palavra-chave 'em' do bloco de iteração 'para'");

            var colecao = Colecao();
            IteracaoPara bloco = Posicionar(new IteracaoPara(para, iterador.Valor, colecao), para);

            BlocoComponente(bloco.Corpo);
            return bloco;
        }
        private Node Colecao()
        {
            if (Verificar(TokenType.AbreTupla))
                return ConjuntoDado();

            Token origem = Consumir(TokenType.Identificador, "coleção de iteração");
            return Valor();
        }
        #endregion

        #region IteracaoPor
        private IteracaoPor IteracaoPor()
        {
            // Token inicial do bloco de iteração 'por': por
            Token por = Consumir(TokenType.Por, "bloco de iteração 'por'");
            var iterador = Consumir(TokenType.Identificador, "variável iteradora dor bloco 'por'");
            Consumir(TokenType.Enquanto, "palavra-chave 'enquanto' do bloco de iteração 'por'");

            var condicao = Condicao();
            Consumir(TokenType.Sendo, "palavra-chave 'sendo'");
            var passo = Passo();

            IteracaoPor bloco = Posicionar(new IteracaoPor(por)
            {
                Iterador = iterador.Valor,
                CondicaoParada = condicao, 
                Passo = passo
            }, por);

            BlocoComponente(bloco.Corpo);
            return bloco;
        }
        #endregion
        #region IteracaoEnquanto
        private IteracaoEnquanto IteracaoEnquanto()
        {
            // Token inicial do bloco de iteração 'enquanto': enquanto
            Token enquanto = Consumir(TokenType.Enquanto, "bloco de iteração 'equanto'");
            Condicao condicao = Condicao();

            IteracaoEnquanto bloco = Posicionar(new IteracaoEnquanto(enquanto, parada: condicao), enquanto);

            BlocoComponente(bloco.Corpo);
            return bloco;
        }
        private Passo Passo()
        {
            Token identificador = Consumir(TokenType.Identificador, "identificador do passo");
            Passo passo = Posicionar(new Nodes.Passo(identificador), identificador);

            if (TokenAtual.Tipo is TokenType.Incremento or TokenType.Decremento)
            {
                Token operador = AvancarToken();
                passo.Operador = operador.Tipo;
                return passo;
            }

            if (TokenAtual.Tipo is TokenType.Igual)
            {
                Token operador = AvancarToken();
                passo.Operador = operador.Tipo;
                passo.NovoValor = Valor();
                return passo;
            }
            RegistrarErro("Passo inválido no laço 'por'.",
                $"Esperado '++', '--', ':' ou '=' após '{identificador.Valor}', mas encontrado {Descrever(TokenAtual)}");
            return passo;
        }
        #endregion
        #endregion

        #endregion


        #region Valor
        /*
         * <valor>                     ::= <literal> | IDENTIFICADOR <resto_valor>
         * <resto_valor>                ::= <construtor> | <mais_acesso>
         */
        private Valor Valor() 
        {
            if (IsLiteral(TokenAtual.Tipo))
            {
                var token = Consumir(TokenAtual.Tipo);
                var literal = Posicionar(new Valor(token) { Literal = new Literal(token) }, token);
                return literal;
            }

            var identificador = Consumir(TokenType.Identificador, "valor");

            var valor = Posicionar(new Valor(identificador), identificador);
            
            if (TokenAtual.Tipo == TokenType.Acesso || TokenAtual.Tipo == TokenType.AbreTupla)
            {
                valor.Acesso = Acesso(identificador);
            }

            if (TokenAtual.Tipo == TokenType.AbreConstrutor)
                valor.Construtor = Construtor();

            return valor;
        }
        #region Acesso
        private Acesso Acesso(Token origem)
        {
            // Atibui o identificador ao acesso, sendo o identificador a origem do acesso
            var acesso = Posicionar(new Acesso(origem) { Identificador = origem.Lexema }, origem);

            while (TokenAtual.Tipo == TokenType.Acesso || TokenAtual.Tipo == TokenType.AbreTupla)
                acesso.Sufixos.Add(Sufixo());

            return acesso;
        }
        private Sufixo Sufixo()
        {
            if (TokenAtual.Tipo == TokenType.Acesso)
            {
                Consumir(TokenType.Acesso, "sufixo de acesso");
                Token identificador = Consumir(TokenType.Identificador, "nome do membro");
                return Posicionar(new SufixoMembro(identificador, identificador.Valor), identificador);
            }
            Consumir(TokenType.AbreTupla, "abertura de índice [");

            SufixoIndice sufixoIndice;
            if (Verificar(TokenType.NumeroInteiro))
            {
                var token = AvancarToken();
                sufixoIndice = Posicionar(new SufixoIndice(token, token.Valor, isVariavel: false), token);
            }
            else if (Verificar(TokenType.Identificador))
            {
                var token = AvancarToken();
                sufixoIndice = Posicionar(new SufixoIndice(token, token.Valor, isVariavel: true), token);
            }
            else
            {
                var token = TokenAtual;
                RegistrarErro("Índice inválido", $"Esperado número inteiro ou identificador, mas encontrado {Descrever(token)}", token);
                sufixoIndice = Posicionar(new SufixoIndice(token, "0"), token);
            }
            ConsumirFechamento(TokenType.FechaTupla, "índice do conjunto");
            return sufixoIndice;
        }
        #endregion
        #endregion Valor
        #endregion
        #endregion

        #region Auxiliares
        /// <summary>Consome o token atual, que era esperado pela gramática, e sai do modo pânico.</summary>
        private Token AvancarToken()
        {
            var atual = TokenAtual;
            if (!FimDeTokens) _posicao++;
            _emPanico = false;
            return atual;
        }

        /// <summary>Pula o token atual sem tratá-lo como reconhecido (recuperação de erro).</summary>
        private void Descartar()
        {
            if (!FimDeTokens && !Verificar(TokenType.FimDeArquivo)) _posicao++;
        }
        /// <summary>Verifica se o TokenAtual é to TokenType passado como parâmetro.</summary>
        private bool Verificar(TokenType tipo) => !FimDeTokens && TokenAtual.Tipo == tipo;
        /// <summary>Verifica se o TokenAtual é o controle passado como string palavra.</summary>
        private bool VerificarComponente() => !FimDeTokens && Utils.IsComponente(TokenAtual.Tipo);
        private Token ConsumirComponente(string? contexto = null)
        {
            if (VerificarComponente()) return AvancarToken();

            RegistrarErro($"Não foi possível consumir token. Esperado componente (página, seção, botão, etc.)" +
                (contexto != null ? $" em {contexto}" : "") +
                $", mas encontrado {Descrever(TokenAtual)}");
            return TokenAtual;
        } 
        
        private bool VerificarControle() => !FimDeTokens && Utils.IsControle(TokenAtual.Tipo);
        /// <summary>
        /// Consome o TokenAtual, comparando, com o método <see cref="Verificar(TokenType)"/>,
        /// com o TokenType esperado e se for verdade, avança o Token, caso contrário, 
        /// armazena o erro por meio do <see cref="RegistrarErro(string)"/>.
        /// </summary>
        /// <returns><see cref="TokenType"/> TokenAtual do Parser.</returns>
        private Token Consumir(TokenType esperado, string? contexto = null)
        {
            if (Verificar(esperado)) return AvancarToken();

            RegistrarErro($"Não foi possível consumir token. Esperado {Nome(esperado)}" +
                (contexto != null ? $" em {contexto}" : "") +
                $", mas encontrado {Descrever(TokenAtual)}");
            return TokenAtual;
        }

        /// <summary>
        /// Consome um delimitador de fechamento sem aninhamento, como ')' e ']'. Se não
        /// for encontrado, registra o erro e pula tokens até ele, ou até o início de outra estrutura.
        /// </summary>
        private void ConsumirFechamento(TokenType fechamento, string contexto)
        {
            if (!Verificar(fechamento))
            {
                Consumir(fechamento, contexto);
                AvancarAte(fechamento, TokenType.AbreBloco, TokenType.FechaBloco, 
                    TokenType.Pagina, TokenType.Seccao, TokenType.Cartao, TokenType.Botao, TokenType.Selo,
                    TokenType.Dados);
            }
            if (Verificar(fechamento)) AvancarToken();
        }

        /// <summary>Pula tokens até um dos pontos de sincronização ou o fim de arquivo.</summary>
        private void AvancarAte(params TokenType[] pontos)
        {
            while (!FimDeTokens && !Verificar(TokenType.FimDeArquivo) && !pontos.Contains(TokenAtual.Tipo))
            {
                Descartar();
            }
        }
        #endregion

        private void RegistrarErro(string titulo) => RegistrarErro(titulo, "");
        private void RegistrarErro(string titulo, string mensagem) => RegistrarErro(titulo, mensagem, TokenAtual);
        /// <summary>
        /// Registra erro, armazenando a mensagem e um Token de entrada (por padrão, TokenAtual).
        /// Caso já esteja em modo Pânico, ele retorna, ignorando esse erro. Caso contrário, ativa
        /// o modo pânico, adiciona o erro a lista do ResultParser para ser listado na lista de erros
        /// posteriormente.
        /// </summary>
        /// <param name="mensagem">Mensagem de erro gerado pela regra de produção do Parser.</param>
        /// <param name="token">Token lido que levantou o erro, com informações de linha e coluna.</param>
        private void RegistrarErro(string titulo, string mensagem, Token token)
        {
            if (_emPanico) return;
            token ??= TokenAtual; //                            if (token == null) token = TokenAtual; 

            _emPanico = true;
            
            _resultado.Erros.Add(new ErroSintatico(titulo, mensagem, token.Linha, token.Coluna, token.Posicao));
        }
        /// <summary>Atribui no Node passado como parâmetro ou qualquer filho dele a linha e coluna do token encontrado. </summary>
        /// <typeparam name="T">Tipo herdado de node.</typeparam>
        /// <param name="node">Node que terá campos atulizados.</param>
        /// <param name="token">Token com linha e coluna que foi encontrado.</param>
        /// <returns>Node com coluna de linha atualizados.</returns>
        private static T Posicionar<T>(T node, Token token) where T : Node
        {
            node.Token = token;
            return node;
        }

        /// <summary>Nome legível de um tipo de token: o próprio símbolo para delimitadores, ex.: ')'.</summary>
        private static string Nome(TokenType tipo)
        {
            return Utils.GetExampleByTokenType(tipo).Length <= 2 ? $"'{Utils.GetExampleByTokenType(tipo)}'" : Utils.GetNomeByTokenType(tipo);
        }
        /// <summary>Método que transforma o Token recebido em texto, iniciado por seu tipo e seguido do lexema.</summary>
        /// <param name="token">Token que será descrito</param>
        /// <returns>Contéudo de texto do tipo do Token e seu lexema.</returns>
        private static string Descrever(Token token) =>
            token.Tipo == TokenType.FimDeArquivo ? "fim de arquivo" : $"{Nome(token.Tipo)} '{token.Lexema}'";
    }
}
