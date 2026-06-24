List<string> lista = new List<string>{};


lista.Add("Banana");
lista.Add("Maça");

Console.WriteLine(lista.Count);

while (true)
{
Console.WriteLine("1 - Adicionar item");
Console.WriteLine("2 - Remover item");
Console.WriteLine("3 - Exibir lista");
Console.WriteLine("4 - Sair");
Console.WriteLine("Escolha uma das opções: ");

    switch (Console.ReadLine())
{
    case "1":
        Console.WriteLine("Quantos itens deseja adicionar? ");
        for (int i = 0; i < int.Parse(Console.ReadLine()!); i++)
        {
            Console.WriteLine($"Digite o item {i + 1}: ");
            lista.Add(Console.ReadLine()!);
        }
        Console.WriteLine("Item adicionado com sucesso!");
        break;

    case "2":
        Console.WriteLine("Digite o item a ser removido: ");
        if (lista.Remove(Console.ReadLine()!))
        {
            Console.WriteLine("Item removido com sucesso!");
        }
        else
        {
            Console.WriteLine("Item não encontrado na lista.");
        }
        break;

    case "3":
        Console.WriteLine("Itens da lista: " + string.Join(", ", lista));
        break;

    case "4":
        Console.WriteLine("Saindo...");
        break;
}

if (Console.ReadLine() == "4")
{
    break;
}


}