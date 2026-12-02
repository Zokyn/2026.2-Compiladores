using Core;
using Lexico;
using Sintatico.Nodes;
namespace Semantico
{
    public class Analisador
    {
        private readonly TabelaSimbolos _tabela = new();
        public List<ErroSemantico> Erros { get; } = new();
        public TabelaSimbolos Tabela => _tabela;
        public void Analisar(Documento documento)
        {
            Erros.Clear();

            foreach (Node filho in documento.Corpo)
            {
                AnalisarNoSintatico(filho);
            }

        }

        private void AnalisarNoSintatico(Node no)
        {
            switch (no)
            {
                case Declaracoes declaracoes:
                    foreach (var declaracao in declaracoes.ListaDeclaracao)
                        AnalisarDeclaracao(declaracao);
                    break;

                case Componente componente:
                    AnalisarComponente(componente);
                    break;

                case Condicional condicional:
                    AnalisarCondicional(condicional);
                    break;

                case IteracaoPara para:
                    AnalisarPara(para);
                    break;

                case IteracaoPor por:
                    AnalisarPor(por);
                    break;

                case IteracaoEnquanto enquanto:
                    AnalisarEnquanto(enquanto);
                    break;
            }
        }
        #region Analisadores
        private void AnalisarDeclaracao(Declaracao declaracao)
        {
            var simbolo = new Simbolo(declaracao.Identificador, GetCategoriaByDefinicao(declaracao.Definicao), GetTipoByDefinicao(declaracao.Definicao), declaracao.Token.Linha, declaracao.Token.Coluna);

            if (!_tabela.Inserir(simbolo))
            {
                RegistrarErro("Declaração duplicada",
                    $"O dado '{declaracao.Identificador}' já foi declarado neste escopo.", 
                    declaracao);
            }
        }
        private void AnalisarComponente(Componente componente)
        {
            if (!string.IsNullOrEmpty(componente.Nome))
            {
                var Simbolo = new Simbolo(componente.Nome, CategoriaSimbolo.Componente, 
                    PrimitivoTipo.Complexo, componente.Linha, componente.Coluna);

                if (!_tabela.Inserir(Simbolo))
                {
                    RegistrarErro("Componente duplicado",
                        $"Já existe um componente ou dado com o nome '{componente.Nome}'.", componente);
                }

                AnalisarConstrutor(componente.Construtor);
                foreach (var filho in componente.Corpo)
                    AnalisarNoSintatico(filho);
            }
        }
        private void AnalisarConstrutor(Construtor construtor)
        {
            foreach (var arg in construtor.Argumentos)
            {
                if (arg is ArgumentoLiteral) continue;

                foreach (var resto in arg.Resto)
                {
                    if (resto is Valor valor)
                        ValidarValor(valor);
                }
            }
        }
        private void AnalisarCondicional(Condicional condicional)
        {
            ValidarCondicao(condicional.Teste);

            _tabela.EnterEscopo();
            foreach (var no in condicional.BlocoSe) 
                AnalisarNoSintatico(no);
            _tabela.ExitEscopo();
        }
        private void AnalisarPara(IteracaoPara para)
        {
            if (para.Colecao is Acesso acesso)
                ValidarAcesso(acesso);

            _tabela.EnterEscopo();
            _tabela.Inserir(new Simbolo(para.Iterador, CategoriaSimbolo.Dado, PrimitivoTipo.Inteiro, para.Linha, para.Coluna));

            foreach (Node no in para.Corpo)
                AnalisarNoSintatico(no);

            _tabela.ExitEscopo();
        }
        private void AnalisarPor(IteracaoPor por)
        {
            _tabela.EnterEscopo();

            // Variável iterador nasce no escopo do laço
            _tabela.Inserir(new Simbolo(por.Iterador, CategoriaSimbolo.Dado, PrimitivoTipo.Inteiro, por.Linha, por.Coluna));

            ValidarCondicao(por.CondicaoParada);

            if (por.Passo.Identificador != por.Iterador && _tabela.Buscar(por.Passo.Identificador) == null)
            {
                _tabela.Inserir(new Simbolo(por.Passo.Identificador, CategoriaSimbolo.Dado, PrimitivoTipo.Inteiro, por.Passo.Linha, por.Passo.Coluna));
            }
        }
        private void AnalisarEnquanto(IteracaoEnquanto enquanto)
        {
            ValidarCondicao(enquanto.CondicaoParada);

            _tabela.EnterEscopo();
            foreach (Node no in enquanto.Corpo)
                AnalisarNoSintatico(no);
            _tabela.ExitEscopo();
        }
        #endregion
        #region Validadores
        private void ValidarCondicao(Condicao condicao)
        {
            ValidarValor(condicao.Comparado);
            if (condicao.Comparativo != null)
                ValidarValor(condicao.Comparativo);
            if (condicao.Proxima != null)
                ValidarCondicao(condicao.Proxima);
        }
        private PrimitivoTipo ValidarValor(Valor valor)
        {
            if (valor.Literal != null)
                return GetTipoByLiteral(valor.Literal);

            if (valor.Acesso != null)
                return ValidarAcesso(valor.Acesso);

            return PrimitivoTipo.ErroSemantico;
        }
        private PrimitivoTipo ValidarAcesso(Acesso acesso)
        {
            var simbolo = _tabela.Buscar(acesso.Identificador);
            if (simbolo == null)
            {
                RegistrarErro("Identificador não declarado",
                    $"'{acesso.Identificador}' não foi declarado neste escopo.", acesso);
                return PrimitivoTipo.ErroSemantico;
            }

            foreach (var sufixo in acesso.Sufixos)
            {
                if (sufixo is SufixoIndice { IsVariavel: true } index && _tabela.Buscar(index.Indice) == null)
                {
                    RegistrarErro("Identificador não declarado",
                        $"'{index.Indice}' não foi declarado neste escopo.", index);
                    return PrimitivoTipo.ErroSemantico;
                }
            }

            return simbolo.Tipo;
        }
        #endregion
        // Get Tipo a partir de Node 
        private static PrimitivoTipo GetTipoByDefinicao(Node? definicao) => definicao switch
        {
            Valor v when v.Literal != null => GetTipoByLiteral(v.Literal),
            ConjuntoDado => PrimitivoTipo.Complexo,
            Construtor => PrimitivoTipo.Complexo,
            _ => throw new ArgumentOutOfRangeException(nameof(definicao), $"Tipo de definição não suportado: {definicao?.GetType().Name}")
        };
        private static CategoriaSimbolo GetCategoriaByDefinicao(Node? definicao) => definicao switch
        {
            Valor v when v.Literal != null => CategoriaSimbolo.Dado,
            ConjuntoDado => CategoriaSimbolo.Tupla,
            Construtor => CategoriaSimbolo.Componente,
            _ => throw new ArgumentOutOfRangeException(nameof(definicao), $"Tipo de definição não suportado: {definicao?.GetType().Name}")
        };

        // Get Tipo a partir de Literal
        private static PrimitivoTipo GetTipoByLiteral(Literal literal)
        {
            TokenType tipo = literal.Token.Tipo;
            switch (tipo)
            {
                case TokenType.TextoLiteral:
                    return PrimitivoTipo.Texto;
                case TokenType.NumeroInteiro:
                    return PrimitivoTipo.Inteiro;
                case TokenType.NumeroReal:
                    return PrimitivoTipo.Real;
                case TokenType.Booleano:
                    return PrimitivoTipo.Booleano;
                default:
                    throw new ArgumentOutOfRangeException(nameof(literal), $"Tipo de literal não suportado: {tipo}");
            }
        }
        private void RegistrarErro(string titulo, string mensagem, Node origem) => Erros.Add(
            new ErroSemantico(titulo, mensagem, origem.Linha, origem.Coluna));
    }
}
