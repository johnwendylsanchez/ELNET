# winOOPReview

A C# Windows Forms desktop application reviewing Object-Oriented Programming (OOP) concepts, such as inheritance, encapsulation and polymorphism, through geometric shape classes and a graphical interface.

## Overview

The project combines shape classes with WinForms screens, so users can interact with the logic visually instead of through a console.

| File | Description |
|------|-------------|
| `Shape.cs` | Base class with shared attributes or virtual/abstract methods |
| `Circle.cs` | Subclass representing a circle |
| `Rectangle.cs` | Subclass representing a rectangle |
| `Square.cs` | Subclass representing a square |
| `Menu.cs` | Menu form for navigating the application |
| `Form1.cs` | Form that handles user input and shows results |
| `Program.cs` | Entry point that launches the starting form |

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework (Windows Forms)
- **IDE:** Visual Studio on Windows

## Project Structure

```text
ELNET/
└── winOOPReview/
    └── winOOPReview/
        └── winOOPReview/
            ├── Properties/          # Assembly and project settings
            ├── Resources/           # Images and icons
            ├── App.config           # Application configuration
            ├── Shape.cs             # Base class
            ├── Circle.cs            # Circle subclass
            ├── Rectangle.cs         # Rectangle subclass
            ├── Square.cs            # Square subclass
            ├── Menu.cs              # Menu form (+ .Designer.cs, .resx)
            ├── Form1.cs             # Form1 (+ .Designer.cs, .resx)
            ├── Program.cs           # Entry point
            └── winOOPReview.csproj  # Project file
```

## How to Run

1. Open the solution file or `winOOPReview.csproj` in Visual Studio.
2. Press **F5** to build and run.
