<h1 align="center">
  <img src="https://raw.githubusercontent.com/devicons/devicon/master/icons/csharp/csharp-original.svg" alt="C# Logo" width="50">
  <br>
  C# Challenges
</h1>

<p align="center">
  <strong>Solving algorithmic problems with clean & efficient C# code.</strong>
</p>

<p align="center">
  <a href="https://github.com/Macedo-Kayki/CSharp-course/commits/main"><img src="https://img.shields.io/github/last-commit/Macedo-Kayki/CSharp-course?style=for-the-badge&color=blueviolet" alt="Last Commit"></a>
  <a href="https://github.com/Macedo-Kayki/CSharp-course/blob/main/LICENSE"><img src="https://img.shields.io/github/license/Macedo-Kayki/CSharp-course?style=for-the-badge&color=green" alt="License"></a>
  <img src="https://img.shields.io/github/repo-size/Macedo-Kayki/CSharp-course?style=for-the-badge&color=orange" alt="Repo Size">
</p>

<hr>

## 🚀 About the Project

This repository is dedicated to my journey in mastering **C# (C Sharp)** through practical coding challenges.

Here I implement solutions for common algorithmic problems, focusing on logic, string manipulation, and mathematical concepts using the .NET ecosystem.

## 🛠️ Tech Stack

<p align="left">
  <a href="https://learn.microsoft.com/en-us/dotnet/csharp/" target="_blank"><img src="https://skillicons.dev/icons?i=cs" height="45" alt="C#" /></a>
  <a href="https://dotnet.microsoft.com/" target="_blank"><img src="https://skillicons.dev/icons?i=dotnet" height="45" alt=".NET" /></a>
  <a href="https://code.visualstudio.com/" target="_blank"><img src="https://skillicons.dev/icons?i=vscode" height="45" alt="VS Code" /></a>
</p>

## 📂 Challenges & Solutions

Below is the list of algorithms implemented so far:

| Category | File | Description |
| :--- | :--- | :--- |
| **String Manipulation** | `Longest_Word.cs` | Finds the longest word in a given sentence or text. |
| **String Manipulation** | `String_Reverse.cs` | Algorithms to reverse strings efficiently. |
| **Algorithms** | `Window_sliding.cs` | Implementation of the **Sliding Window** technique for array optimization. |
| **Mathematics** | `maths_combinations.cs` | Logic to calculate combinations and permutations. |

## 🧠 Why C#?

I chose C# to build strong foundations in **Object-Oriented Programming (OOP)** and to leverage the powerful **.NET** framework for scalable applications.

## 🤝 Contributing

Feel free to fork this repository, suggest better solutions, or add new challenges!

## 👨‍💻 Author

<p align="center">
  <img src="https://github.com/Macedo-Kayki.png" width="100px;" alt="" style="border-radius: 50%;"/>
  <br />
  <sub><b>Kayki Macedo</b></sub>
</p>

<p align="center">
  <a href="https://linkedin.com/in/kayki-macedo" target="_blank"><img src="https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white" target="_blank"></a>
  <a href="mailto:macedokayki@gmail.com"><img src="https://img.shields.io/badge/Gmail-D14836?style=for-the-badge&logo=gmail&logoColor=white" target="_blank"></a>
</p>

<p align="center">
  Did you like this repository? Leave a star! ⭐
</p>

## Study path

1. Start with the string exercises in the table above, then try combinations and sliding windows.
2. Explore [Pedido](Estudos/Pedido.cs). The class validates each item and uses LINQ Sum to add decimal subtotals.
3. Follow [the API](Estudos/Program.cs) from GET /pedido to the asynchronous JSON reader. Cancellation flows from the request to the file reader.

### Study example with .NET 8 SDK

From the repository root, run the [checks](Estudos/Testes.cs) and start the local API.

```sh
dotnet run --project Estudos -- --test
dotnet run --project Estudos -- --urls http://127.0.0.1:5187
```

Open http://127.0.0.1:5187/pedido in a browser. Two notebooks at 12.50 and a pen at 3.75 produce `{"total":28.75}`. Change a quantity in [itens.json](Estudos/itens.json) and refresh. Restore the sample before running the checks again. Stop the server with Ctrl+C.
