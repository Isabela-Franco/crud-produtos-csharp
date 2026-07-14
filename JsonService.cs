using System.Text.Json;

public static class JsonService
{
    public static void Salvar(List<string> lista)
    {
        File.WriteAllText("lista.json", 
        JsonSerializer.Serialize(lista));
    }

    public static List<string> Carregar()
    {
        if (! File.Exists("lista.json"))
        {
            return new List<string>();
        }

        string json = File.ReadAllText("lista.json");
        return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
    }
}
    