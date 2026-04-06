# 🧮 CalculatorApp

A **modern, production-ready Windows Forms Calculator** built with **C# and .NET 8**.  
Inspired by the clean iOS calculator aesthetic, featuring full keyboard support, operator chaining, and robust error handling.

---

## 📸 Screenshots

<img width="363" height="606" alt="image" src="https://github.com/user-attachments/assets/892138fb-b170-422d-85ad-be1a38b20323" />

| Main View | Error State |
|-----------|-------------|
| _(screenshot)_ | _(screenshot)_ |

---

## ✨ Features

### Basic Operations
| Button | Function |
|--------|----------|
| `+` | Addition |
| `−` | Subtraction |
| `×` | Multiplication |
| `÷` | Division |

### Advanced Features
- **C** — Clear all state (reset to 0)
- **⌫** — Backspace (delete last digit)
- **+/−** — Toggle positive/negative
- **%** — Percentage (÷ 100)
- **.** — Decimal point (one per number)
- **Operator chaining** — `3 + 5 × 2 =` works correctly
- **Keyboard input** — Full keyboard support (see below)
- **Error handling** — Divide by zero, overflow, invalid input
- **Dynamic font sizing** — Display adjusts for long numbers

### Keyboard Shortcuts
| Key | Action |
|-----|--------|
| `0–9` | Digit input |
| `+` `-` `*` `/` | Operators |
| `Enter` / `=` | Calculate |
| `Backspace` | Delete last digit |
| `Escape` | Clear all |
| `.` | Decimal point |
| Numpad keys | All work too |

---

## 🏗️ Project Structure

```
CalculatorApp/
│── CalculatorApp.sln              # Visual Studio solution
│── .gitignore                     # Git ignore rules
│── README.md                      # This file
│
└── CalculatorApp/
    ├── Program.cs                 # Entry point, DPI config
    ├── Form1.cs                   # UI event handlers (mouse + keyboard)
    ├── Form1.Designer.cs          # Auto-generated control layout
    ├── Form1.resx                 # Form resources
    ├── CalculatorLogic.cs         # ⭐ Pure calculator engine (no UI)
    ├── CalculatorApp.csproj       # Project file (.NET 8, WinForms)
    │
    ├── Properties/
    │   ├── AssemblyInfo.cs        # Assembly metadata
    │   ├── Resources.resx         # App resources
    │   └── Settings.settings      # App settings
    │
    └── Assets/
        └── calculator.ico         # (optional) App icon
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (Windows only for WinForms)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) **or** VS Code with C# extension

### Option A — Run via Visual Studio 2022

1. Open `CalculatorApp.sln` in Visual Studio 2022
2. Set `CalculatorApp` as the startup project (right-click → Set as Startup Project)
3. Press **F5** to build and run

### Option B — Run via .NET CLI

```bash
# Navigate to the inner project folder
cd CalculatorApp/CalculatorApp

# Restore dependencies
dotnet restore

# Build in Release mode
dotnet build -c Release

# Run the application
dotnet run
```

### Option C — Publish a standalone EXE

```bash
cd CalculatorApp/CalculatorApp

dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o ./publish
```

The single-file executable will be in `./publish/CalculatorApp.exe`.

---

## 🧪 Running Tests

> Unit tests for `CalculatorLogic` can be added using xUnit or MSTest.  
> Example test project structure:

```
CalculatorApp.Tests/
├── CalculatorLogicTests.cs
└── CalculatorApp.Tests.csproj
```

Example test:

```csharp
[Fact]
public void Division_ByZero_ReturnsError()
{
    var calc = new CalculatorLogic();
    calc.AppendDigit('1');
    calc.AppendDigit('0');
    calc.SetOperator("/");
    calc.AppendDigit('0');
    var result = calc.Calculate();
    Assert.True(result.IsError);
}
```

---

## 🏛️ Architecture

The project follows a clean separation of concerns:

```
┌──────────────────────┐
│      Form1.cs        │  ← UI Layer (events, display updates)
│   Form1.Designer.cs  │  ← Control layout & styling
└──────────┬───────────┘
           │ calls
┌──────────▼───────────┐
│   CalculatorLogic.cs │  ← Business Logic (pure C#, no UI)
│   CalculatorResult   │  ← Result record (value + error)
└──────────────────────┘
```

**Key design decisions:**
- `CalculatorLogic` has **zero UI dependencies** — easy to unit test
- `CalculatorResult` is a C# `record` — immutable, value-equality
- Button styling uses a **factory method** with `ButtonType` enum
- Keyboard input uses `KeyPreview = true` on the form level

---

## 🐙 GitHub Setup

### 1. Initialize a Git Repository

```bash
cd CalculatorApp   # root folder (where .sln lives)

git init
git add .
git commit -m "Initial commit: CalculatorApp v1.0"
```

### 2. Create a GitHub Repository

Go to [github.com/new](https://github.com/new) and create a new repository named `CalculatorApp`.

### 3. Push to GitHub

```bash
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/CalculatorApp.git
git push -u origin main
```

### 4. Subsequent Commits

```bash
git add .
git commit -m "feat: add percentage button"
git push
```

---

## 📋 Changelog

| Version | Changes |
|---------|---------|
| 1.0.0 | Initial release — full calculator with keyboard support |

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
