# Classe Contador

## Descrição

Este projeto implementa uma classe `Contador` que encapsula um valor usado para contagem de itens ou eventos. A classe fornece métodos essenciais para manipulação e consulta do contador de forma controlada e segura.

## Funcionalidades

A classe `Contador` oferece os seguintes métodos:

- **Zerar**: Reinicia o contador para zero
- **Incrementar**: Aumenta o valor do contador em uma unidade  
- **Retornar valor**: Obtém o valor atual do contador

## Características da Implementação

### Encapsulamento
- O atributo `valor` é declarado como `private`, garantindo que só possa ser acessado através dos métodos da classe
- Métodos públicos controlam o acesso ao valor interno

### Métodos Principais
- `Zerar()`: Define o valor como 0
- `Incrementar()`: Adiciona 1 ao valor atual
- `ObterValor()`: Retorna o valor atual (método getter)