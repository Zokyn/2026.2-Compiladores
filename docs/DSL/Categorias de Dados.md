# Categorias de Dados 

Categorias de Dados inferem mais o que simplesmente o tipo do valor como um primitivo (int, bool, float), mas servem para estrutura complexas, como objetos e tuplas, sejam classificada além do valor do tipo do valor de seus atributos ou itens.

1. **Primitivo** (TEXTO, NUMERO_REAL, ...)
2. **Objeto**: estrutura composta por propriedades com valores atribuidos às estas.
   - *Por ora:* objetos possuem exclusivamente propriedades, não possuem métodos.
3. **Tupla**: Lista com indice ordenado implicito para cada item que compartilham de um tipo primitivo comum
   - é papel do analisador semântico garantir que todos os itens de uma tupla possui seu
   - *Por ora:* tuplas são ordenadas sempre implicitamente. Não é possível atribuir valores numeros inteiros a itens de forma de ordena-los explicitamente. Será necessário uma estrutura de dados mais complexa para isso, como um dicionário.
4. **Componente**: estrutura com propriedades já predefinidas, podendo ter seus atributos definidos por meio de argumento nomeado ou apenas posicionais.
   - Deve haver um documento ou estrutura interna do compilador que defina a estrutura dada para cada "tipo de componente" baseado no seu nome  
5. **Erro**


- [ ] Decidir se Componetes serão considerado Objetos ou haverá uma discriminação entre Construtore de Dados e Construtores de Componentes

