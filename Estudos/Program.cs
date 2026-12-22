if (args.Contains("--test"))
{
    await Testes.ExecutarAsync();
    return;
}

var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/pedido", async (CancellationToken token) =>
{
    await using var arquivo = File.OpenRead("itens.json");
    var pedido = await Pedido.LerAsync(arquivo, token);
    return Results.Ok(new { pedido.Total });
});
app.Run();
