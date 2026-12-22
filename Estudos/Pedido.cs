public record Item(string Nome, decimal Preco, int Quantidade)
{
    public decimal Subtotal => Preco * Quantidade;
}

public class Pedido
{
    private readonly List<Item> itens = new();

    public void Adicionar(Item item)
    {
        if (item.Preco < 0 || item.Quantidade <= 0)
            throw new ArgumentException("Preço ou quantidade inválida.");
        itens.Add(item);
    }

    public decimal Total => itens.Sum(item => item.Subtotal);

    public static async Task<Pedido> LerAsync(Stream origem, CancellationToken token)
    {
        var pedido = new Pedido();
        await foreach (var item in System.Text.Json.JsonSerializer
            .DeserializeAsyncEnumerable<Item>(origem, cancellationToken: token))
        {
            pedido.Adicionar(item ?? throw new ArgumentException("Item nulo."));
        }
        return pedido;
    }
}
