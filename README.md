# ELNET: C# .NET OOP Projects

A collection of C# console and Windows Forms applications created for ELNET, demonstrating Object-Oriented Programming (OOP) concepts such as inheritance, encapsulation and polymorphism.

## Included Projects

| Project | Type | Description |
|---------|------|-------------|
| `conEmployee` | Console app | Employee types (`CommissionEmployee`, `HourlyEmployee`) inheriting from `Employee` |
| `conShape` | Console app | Shapes (`Circle`, `Rectangle`, `Square`) built on a `Shape` base class |
| `winOOPReview` | Windows Forms app | The shape classes with interactive forms (`Menu` and `Form1`) |

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework (console and Windows Forms)
- **IDE:** Visual Studio on Windows

## Repository Structure

```text
ELNET/
├── conEmployee/
│   ├── conEmployee.slnx
│   └── conEmployee/
│       ├── Employee.cs
│       ├── CommissionEmployee.cs
│       ├── HourlyEmployee.cs
│       ├── Program.cs
│       └── conEmployee.csproj
├── conShape/
│   └── conShape/
│       ├── conShape.slnx
│       └── conShape/
│           ├── Shape.cs
│           ├── Circle.cs
│           ├── Rectangle.cs
│           ├── Square.cs
│           ├── Program.cs
│           └── conShape.csproj
└── winOOPReview/
    └── winOOPReview/
        └── winOOPReview/
            ├── Shape.cs
            ├── Circle.cs
            ├── Rectangle.cs
            ├── Square.cs
            ├── Menu.cs
            ├── Form1.cs
            ├── Program.cs
            └── winOOPReview.csproj
```

## How to Run

1. Clone or download the repository on a Windows machine.
2. Open a project in Visual Studio:
   - `conEmployee/conEmployee.slnx`
   - `conShape/conShape/conShape.slnx`
   - `winOOPReview/winOOPReview/winOOPReview/winOOPReview.csproj`
3. Press **F5** (debug) or **Ctrl + F5** (run without debugging).
