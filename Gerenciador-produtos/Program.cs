List<string> lista = new List<string>{};

Console.WriteLine("1 - Adicionar item");
Console.WriteLine("2 - Remover item");
Console.WriteLine("Escolha uma das opções: ");

switch (Console.ReadLine())
{
    case "1":
        Console.WriteLine("Digite o item a ser adicionado: ");
        lista.Add(Console.ReadLine()!);
        break;

    case "2":
        Console.WriteLine("Digite o item a ser removido: ");
        lista.Remove(Console.ReadLine()!);
        break;
}

lista.Add("Banana");
lista.Add("Maça");


Console.WriteLine("Itens da lista: " + string.Join(", ", lista));
