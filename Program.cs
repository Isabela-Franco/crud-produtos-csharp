List<string> lista = JsonService.Carregar();

Console.WriteLine(lista.Count);

int opcao = -1;

while (opcao != 0)
{
    ProdutoService.Menu();
    Console.WriteLine("Escolha uma das opções: ");
    opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
{
    case 1:
        Console.WriteLine("Quantos itens deseja adicionar? ");
        int quantidade = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine($"Digite o item {i + 1}: ");
                ProdutoService.Adicionar(lista, Console.ReadLine()!);
            }

        JsonService.Salvar(lista);
        break;

    case 2:
        Console.WriteLine("Digite o item a ser removido: ");
        string item = Console.ReadLine()!;
        ProdutoService.Remover(lista, item);
        JsonService.Salvar(lista);
        break;

    case 3:
        ProdutoService.MostrarLista(lista);
        break;

    case 4:
        for (int i = 0; i < lista.Count; i++)
        {
            Console.WriteLine($"{i} - {lista[i]}");
        }
        Console.WriteLine("Digite o índice do item a ser alterado: ");
        int indice = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Digite o novo valor do item: ");
        string novoItem = Console.ReadLine()!;
        ProdutoService.Alterar(lista, indice, novoItem);
        JsonService.Salvar(lista);
        break;

    case 0:
        Console.WriteLine("Saindo...");
        break;
        
}

lista = JsonService.Carregar();
JsonService.Salvar(lista);


}