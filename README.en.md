[Português](README.md) · **English**

# C# challenges and .NET studies

## Algorithms

Start with the standalone exercises in the root directory. Each file explores one technique.

- [Longest word](Longest_Word.cs) and [text reversal](String_Reverse.cs) for string manipulation.
- [Sliding window](Window_sliding.cs) to find the shortest substring containing the required characters.
- [Recursion](maths_combinations.cs) to count valid combinations of parentheses.

## Order API

In the [Estudos](Estudos) sample project, the [Pedido](Estudos/Pedido.cs) class validates items and sums their subtotals with LINQ. Follow the [GET /pedido endpoint](Estudos/Program.cs) to the asynchronous JSON reader. Request cancellation propagates to the file reader.

With the .NET 8 SDK, run the [checks](Estudos/Testes.cs) and start the API from the repository root.

```sh
dotnet run --project Estudos -- --test
dotnet run --project Estudos -- --urls http://127.0.0.1:5187
```

Open http://127.0.0.1:5187/pedido in a browser. Two notebooks at 12.50 and a pen at 3.75 produce `{"total":28.75}`. Change a quantity in [itens.json](Estudos/itens.json) and refresh. Restore the sample before rerunning the checks. Stop the server with Ctrl+C.

Suggestions for alternative solutions and new challenges are welcome.

---

[Kayki Macedo](https://github.com/Macedo-Kayki) · [LinkedIn](https://linkedin.com/in/kayki-macedo) · [Email](mailto:macedokayki@gmail.com)
