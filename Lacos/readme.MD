# Laços de Repetição
- Laços de repetição são também controladores de fluxo do programa;
- Em C# temos 4 tipos de laços de repetição, cada um adequado à uma situação:
  - `while (condicao){}`;
  - `do{} while(condicao);`;
  - `for(inicialização;condicao;incremento)`;
  - `foreach(elemento: coleção)` -> esse só será visto após `array`.

## `while(condicao){}`
- Assim como os condicionais também têm uma condição associada a eles.
- Essa condição determina quantas vezes um bloco de programa será repetido.
- Alguma coisa dentro do laço precisa mudar a condição, caso contrário ele se repetirá infinitamente.
- Se a condição já começar falsa, o bloco do laço não é executado nenhuma vez.
- **Cuidado com a declaração de variável dentro do bloco do laço pois ela não existirá quando o bloco terminar**.

```
    while (condicao){
        //bloco
    }
```
![while.png](figuras/while.png)


### Como projetar um `while`?

Há sempre 3 itens que devemos planejar para criar um laço:
- **A condição**: 
  - Qual a situação da existência do laço?
  - Aqui devemos elaborar uma *expressão booleana* que determine sob qual circunstâncias 
    devemos continuar a execução de um bloco.
- **A inicialização**: 
  - Como preparar o código para começar o laço?
  - O que devemos "arrumar" antes do laço começar?
- **Atualização**:
  - Devemos garantir que as variáveis e/ou condições de existência do laço sejam atualizadas
    a cada volta do laço. Caso contrário entraríamos em um loop infinto.

- Teste os exemplos:
  - [WhileExemplo1.cs](src/WhileExemplo1.cs);
  - [WhileExemplo2.cs](src/WhileExemplo2.cs).


### Exercícios com `while`

Para todos os exercícios, determine o que é a condição, a inicialização e a atualização e dê o código:

- Faça um programa que leia um número e mostre a tabuada com todas as linhas da forma: "3x0 = 0".
- Faça um programa que mostre os valores de 10 até 0.
- Faça um programa que, leia um número de início e um de término, some todos os números nesse intervalo.
- Faça um programa que, leia um número de início e um de término some todos os números nesse intervalo que são múltiplos de 3.
- Faça um programa que leia vários números até ser digitado um número 0. Nesse momento então
  o programa apresenta a quantidade de números lidos;

![barraRoxa.png](figuras/barraRoxa.png)

##`do{}while(condicao);`
- Assemelha-se ao laço anterior, mas a condição é analisada no final do bloco, não no início.
- Garante que o bloco sempre será executado pelo menos uma vez;
- É comum que a inicialização (não a declaração) da condição seja feita já dentro do laço.
- É geralmente o laço utilizado quando a repetição depende da leitura de algum valor.
```
    do{
      //bloco
    while (condicao);
```
![dowhile.png](figuras/dowhile.png)

### Como projetar um `do-while`?

- A **condição**: mesmo processo do `while`, pense em qual a condição de existência do laço;
- A **inicialização**: aqui muda um pouco pois podemos deixar a inicialização para ser feita na 1a passada do laço.
- A **atualização**: deve garantir também que o laço vai parar em algum momento.

- Teste os exemplos:
  - [DoWhileExemplo1.cs](src/DoWhileExemplo1.cs);
  - [DoWhileExemplo2.cs](src/DoWhileExemplo2.cs).

### Exercícios com `do-while`

Para todos os exercícios do `while` feitos anteriormente, refaça-os agora com `do-while` e diga se na sua opinião o 
código ficou melhor, pior ou tanto faz.

![barraRoxa.png](figuras/barraRoxa.png)

## `for(inicialização, condição, incremento)`
- É um laço especializado em situações específicas:
  - Número fixo de execuções;
  - Contador(es) associado(s);
- O fluxograma é o mesmo do `while` com um contador.

```
  for(inicialização, condicao, atualização){
      bloco
  }
```
- Note que simplesmente os componentes do `while` foram incorporados em 
  um único comando.

### `for` com uma única variável
- Esse é o formato mais tradicional;
- Na **inicialização** uma variável deve ser inicializada. 
  - Se ela for declarada **dentro** do `for`, seu escopo é apenas o bloco
    do `for`, quando acabar o laço ela não existe mais.
  - 
- A **condição** obrigatoriamente deve ser alguma expressão lógica (de valor booleano)
  que utilize a variável associada.
- A **atualização** geralmente é um incremento, mas pode ser qualquer outra operação 
  matemática com a variável associada.
- Observação: É possível deslocar a inicialização e a atualização para fora do comando 
  `for`, mas nesse caso, prefira um `while`.
- Teste os exemplos:
  - [ForUnicaVariavel.cs](src/ForUnicaVariavel.cs).

### `for` com multiplas variáveis
- Podemos ter mais de uma variável associada para diminuir a complexidade matemática de
  laços nos quais é preciso utilizar valores que aumentam e diminuem.
- As variáveis associadas devem ser **do mesmo tipo**.
- Na **inicialização** inicializamos as variáveis associadas, separando cada inicialização
  com vírgula `","`.
- Na **condição** devemos utilizar 1 ou mais variáveis associadas combinadas em expressões
  lógico-matemáticas.
- Na **atualização** devemos atualizar preferencialmente todas as variáveis associada.
- Um laço com múltiplas variáveis **não provoca o efeito de laços aninhados** pois ele não
  _multiplica_  as execuções. 
- Teste os exemplos:
  - [ForMultiplasVariaveis.cs](src/ForMultiplasVariaveis.cs).

### Exercícios com `for`
Para todos os exercícios do `while` feitos anteriormente, refaça-os agora com `for` (quando possível)
e diga se na sua opinião o código ficou melhor, pior ou tanto faz.

![barraRoxa.png](figuras/barraRoxa.png)

## Laços Aninhados
- Assim como aninhamos condicionais, também podemos aninhas laços.
- Se o laço externo deverá executar `n` vezes e o externo `m` vezes, no total
  o bloco do laço interno será executado `n*m` vezes.
- Principais finalidades:
  - Criar matrizes e tabelas;
  - Criar todas as combinações possíveis de valores ou situações (soluções exaustivas).
- Teste os exemplos:
  - [Aninhado_QuadradoDeAsterisco.cs](src/Aninhado_QuadradoDeAsterisco.cs);
  - [Aninhado_QuadradoDeNumeros.cs](src/Aninhado_QuadradoDeNumeros.cs);
  - [Aninhado_TrianguloDeNumeros.cs](src/Aninhado_TrianguloDeNumeros.cs);
  - [Aninhado_LimiteMultiplicacao.cs](src/Aninhado_LimiteMultiplicacao.cs);


![barraRoxa.png](figuras/barraRoxa.png)

## `break`
- O `break` em Java interrompe um loop imediatamente, fazendo com que o programa 
  saia do laço e continue a execução do código depois dele.
- Pode ser utilizado em qualquer tipo de laço.
- No caso de ocorrer em laços aninhados:
  - Sai apenas do laço mais interno.
- Teste os exemplos:
  - [BreakFor.cs](src/BreakFor.cs); 
  - [BreakWhile.cs](src/BreakWhile.cs);
  - [BreakDoWhile.cs](src/BreakDoWhile.cs);
  - [Break_LimiteMultiplicacao.cs](src/Break_LimiteMultiplicacao.cs).

### Boas Práticas:
- Use `break` para evitar loops desnecessários → Quando já encontrou o que precisa. 
- Use `break` em loops infinitos (`while (true)`) para garantir uma condição de saída. 
- Use `break label` com moderação → Apenas quando realmente precisar sair de um loop.
- Evite abusar do break, pois pode tornar o código menos legível. 
  Em alguns casos, usar um return dentro de um método pode ser uma alternativa melhor.


![barraRoxa.png](figuras/barraRoxa.png)

## `continue`
- O comando `continue` em Java é usado para pular a execução de uma iteração de um loop 
  e continuar para a próxima repetição.
- Diferente do `break`, que sai do loop, o continue apenas ignora a parte restante da 
  iteração atual e segue para a próxima.
- Funciona em `for`, `while` e `do-while`.
- Use continue para melhorar a legibilidade, evitando if-else desnecessários.
- Evite continue em loops simples, pois pode tornar o código confuso.
- Se possível, prefira reformular a lógica para não depender de continue.
- Tenha cuidado com continue em loops while, pois ele pode causar loops infinitos.
- Evite abusar de continue com rótulos, pois pode complicar a leitura do código.

- Teste os exemplos:
  - [ContinueWhile.cs](src/ContinueWhile.cs);
  - [ContinueDoWhile.cs](src/ContinueDoWhile.cs);
  - [ContinueFor.cs](src/ContinueFor.cs);
  - [ContinueComRotulo.cs](src/ContinueComRotulo.cs);
  - [BreakXContinue.cs](src/BreakXContinue.cs).
  
![barraRoxa.png](figuras/barraRoxa.png)


## `goto`
- o `goto` é uma espécie de `break` mas que desvia um pedaço do programa;
- É um resquício de uma época em que os programas não eram estruturados e sim baseados em linhas de execução;
- Pode ser utilizado quando temos laços aninhados e desejamos sair do laço mais externo.
- Teste os exemplos: 
    - [BreakComRotulo.cs](src/BreakComRotulo.cs).
    - [ContinueComRotulo.cs](src/ContinueComRotulo.cs).

#### Boas Práticas:
- Se houver outra organização que possa evitá-lo de uma forma limpa, evite.
- Não utilize fora dessa situação.

![barraRoxa.png](figuras/barraRoxa.png)

## Exercícios Gerais

1 - Faça um programa que peça uma senha para o usuário e só pare quando for a senha correta ("abcd1234").

2 -  Uma rua que hoje tem 100 casas enumeradas de 1 até 100. O novo Plano Diretor do bairro modificará a enumeração
  das casas de forma que:
  - o número 1 mudará para 300;
  - o número 2 mudará para 298;
  - o número 3 mudará para 296;
  - e assim sucessivamente com as casas diminuindo de 2 em 2, conforme aumentam os números atuais.
  - Faça um programa que dê o número atual e o novo número correspondente.

3 - Faça um programa que sorteie um número entre 1 e 10 e leia respostas do usuário até que ele 
    acerte o número sorteado. A cada resposta, o programa deve dizer se o número sorteado é menor,
    maior ou igual ao digitado.
- Olhe o programa [Aleatorio.cs](src/Aleatorio.cs) para ver como sortear um número inteiro em java.

4 - Faça um programa que leia um valor (entre 1 e 50) e desenhe um quadrado com o triângulo superior de `-`
    e o triângulo inferior de `|`. Exemplo com valor = 5:

``` 
    | - - - - 
    | | - - - 
    | | | - - 
    | | | | - 
    | | | | |
```
 

5 - Faça um programa que leia um número entre 2 e 100 e diga se ele é primo.
- Um número é primo se ele só é divisível por 1 e por ele mesmo.
- Faça um laço que comece em 2 e vá até a raiz quadrada (arredondada para cima) do número lido.
- Se encontrar algum desses valores (2..raiz) que divida o número lido, então ele não é primo.
- Se não houver valor que o divida, então ele é primo.
- Olhe o programa [RaizQuadrada.cs](src/RaizQuadrada.cs) para ver como calcular a raiz quadrada de um número
  e arredondá-la para cima.



![barraRoxa.png](figuras/barraRoxa.png)
