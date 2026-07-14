


List<string> lista = JsonService.Carregar();

Console.WriteLine(lista.Count);

void adicionarItem(string item)
{
    lista.Add(item);
}

void removerItem(string item)
{
    if (lista.Remove(item))
    {
        Console.WriteLine("Item removido com sucesso!");
    }
    else
    {
        Console.WriteLine("Item não encontrado na lista.");
    }
}

void mostraLista()
{
    Console.WriteLine("Itens da lista: " + string.Join(", ", lista));
}

void menu()
{
    Console.WriteLine(" ");
    Console.WriteLine("1 - Adicionar item");
    Console.WriteLine("2 - Remover item");
    Console.WriteLine("3 - Exibir lista");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("");
}
int opcao = -1;

while (opcao != 0)
{
    menu();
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
            adicionarItem(Console.ReadLine()!);
        }
        Console.WriteLine("Itens adicionados com sucesso!");
        JsonService.Salvar(lista);
        break;

    case 2:
        Console.WriteLine("Digite o item a ser removido: ");
        removerItem(Console.ReadLine()!);
        JsonService.Salvar(lista);
        break;

    case 3:
        mostraLista();
        break;

    case 0:
        Console.WriteLine("Saindo...");
        break;
        
}

lista = JsonService.Carregar();
JsonService.Salvar(lista);


}