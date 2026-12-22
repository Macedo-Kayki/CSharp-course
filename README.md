**Português** · [English](README.en.md)

# Desafios de C# e estudos de .NET

## Algoritmos

Comece pelos exercícios independentes na raiz. Cada arquivo explora uma técnica.

- [Maior palavra](Longest_Word.cs) e [inversão de texto](String_Reverse.cs) para praticar strings.
- [Janela deslizante](Window_sliding.cs) para encontrar o menor trecho que contém os caracteres pedidos.
- [Recursão](maths_combinations.cs) para contar combinações válidas de parênteses.

## API de pedidos

No projeto de estudo [Estudos](Estudos), a classe [Pedido](Estudos/Pedido.cs) valida os itens e soma os subtotais com LINQ. Acompanhe a [rota GET /pedido](Estudos/Program.cs) até a leitura assíncrona do JSON. O cancelamento da requisição chega ao leitor do arquivo.

Com o SDK .NET 8, rode os [testes](Estudos/Testes.cs) e inicie a API na raiz do repositório.

```sh
dotnet run --project Estudos -- --test
dotnet run --project Estudos -- --urls http://127.0.0.1:5187
```

Abra http://127.0.0.1:5187/pedido no navegador. Dois cadernos de 12,50 e uma caneta de 3,75 resultam em `{"total":28.75}`. Altere uma quantidade em [itens.json](Estudos/itens.json) e atualize a página. Restaure os valores antes de repetir os testes. Use Ctrl+C para encerrar.

Sugestões de soluções e novos desafios são bem-vindas.

---

[Kayki Macedo](https://github.com/Macedo-Kayki) · [LinkedIn](https://linkedin.com/in/kayki-macedo) · [Email](mailto:macedokayki@gmail.com)
