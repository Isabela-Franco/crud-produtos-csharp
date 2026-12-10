# Gerenciador de Lista em C# — CRUD com JSON

Aplicativo de console em C# para gerenciar uma lista de itens de texto, com os dados salvos em `lista.json`. As operações são adicionar, remover, exibir e alterar itens.

## Funcionalidades

- Adicionar um ou mais itens à lista
- Remover um item pelo valor exato
- Exibir todos os itens da lista
- Alterar um item pelo índice
- Persistência automática em `lista.json` após cada operação de escrita

## Tecnologias

- C# e .NET 10
- `System.Text.Json` (biblioteca padrão)
- Sem dependências externas

## Estrutura

```text
Program.cs                   # Menu e fluxo do programa (ponto de entrada)
ProdutoService.cs            # Adicionar, remover, alterar e exibir itens
JsonService.cs               # Salvar e carregar a lista em lista.json
Gerenciador-produtos.csproj  # Projeto .NET 10
lista.json                   # Itens salvos
```

## Como rodar

Na pasta do projeto (é preciso ter o SDK do .NET 10 instalado):

```bash
dotnet run
```

## Exemplo de uso

```text
1 - Adicionar item
2 - Remover item
3 - Exibir lista
4 - Alterar item
0 - Sair

Escolha uma das opções: 1
Quantos itens deseja adicionar? 2
Digite o item 1: Maçã
Digite o item 2: Pera
Item adicionado com sucesso!
```
