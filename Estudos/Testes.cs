public static class Testes
{
    public static async Task ExecutarAsync()
    {
        var vazio = new Pedido();
        if (vazio.Total != 0) throw new Exception("Pedido vazio");

        foreach (var item in new[] { new Item("A", -1, 1), new Item("B", 2, 0) })
        {
            try
            {
                vazio.Adicionar(item);
                throw new Exception("Item inválido aceito");
            }
            catch (ArgumentException) { }
        }

        await using var arquivo = File.OpenRead("itens.json");
        var pedido = await Pedido.LerAsync(arquivo, CancellationToken.None);
        if (pedido.Total != 28.75m) throw new Exception("Total incorreto");
        Console.WriteLine("4 checks passed");
    }
}
