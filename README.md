# My .NET Console Application

This is a basic C# .NET console application.

## 🛠 Prerequisites

- [.NET SDK 6.0 or later](https://dotnet.microsoft.com/download)
- Command line terminal (PowerShell, Bash, or Command Prompt)

To verify that .NET is installed, run:

```bash
dotnet --version
```

---

## 🚀 How to Run the Application

1. Open terminal and navigate to the project folder (where `CardGame.csproj` is located).
2. Run the following commands:

```bash
dotnet restore      # Restores dependencies (optional for SDK-style projects)
dotnet build        # Builds the project
dotnet run          # Runs the application
```

---

## 🧪 How to Run Tests

1. Navigate to the test project directory:

```bash
cd CardGame/CardGameTest.Tests
```

2. Run tests:

```bash
dotnet test
```

## 🔧 Common Commands

| Action           | Command                |
|------------------|------------------------|
| Restore packages | `dotnet restore`       |
| Build project    | `dotnet build`         |
| Run app          | `dotnet run`           |
| Run tests        | `dotnet test`          |
| Clean build      | `dotnet clean`         |

---

## 🔍 Notes

- You do not need Visual Studio. The project can be fully built and run from the command line using the .NET CLI.
- The app entry point is `Program.cs`.

---

## 📜 License

This project is open-source. You may use it freely for learning and development.
