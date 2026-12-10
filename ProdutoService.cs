public static class ProdutoService
{
    public static void Adicionar(List<string> lista, string item)
    {
        lista.Add(item);
        Console.WriteLine("Item adicionado com sucesso!");
    }

    public static void Remover(List<string> lista, string item)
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

    public static void Alterar(List<string> lista, int indice, string novoItem)
    {
        if (indice < 0 || indice >= lista.Count)
        {
            Console.WriteLine("Índice inválido.");
            return;
        }

        lista[indice] = novoItem;
        Console.WriteLine("Item alterado com sucesso!");
    }

    public static void MostrarLista(List<string> lista)
    {
        Console.WriteLine("Itens da lista: " + string.Join(", ", lista));
    }

    public static void Menu()
    {
        Console.WriteLine(" ");
        Console.WriteLine("1 - Adicionar item");
        Console.WriteLine("2 - Remover item");
        Console.WriteLine("3 - Exibir lista");
        Console.WriteLine("4 - Alterar item");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("");
}
}