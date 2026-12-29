# conShape

A C# console application demonstrating Object-Oriented Programming (OOP) concepts, such as inheritance, encapsulation and polymorphism, using geometric shapes.

## Overview

Shared members are kept in a base class, and shape-specific calculations (typically area and perimeter) are in derived classes.

| File | Description |
|------|-------------|
| `Shape.cs` | Base class with common attributes or virtual/abstract methods |
| `Circle.cs` | Subclass representing a circle |
| `Rectangle.cs` | Subclass representing a rectangle |
| `Square.cs` | Subclass representing a square |
| `Program.cs` | Entry point that creates and tests the shapes in the console |

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework console application
- **IDE:** Visual Studio (`.slnx` solution format)

## Project Structure

```text
ELNET/
└── conShape/
    └── conShape/
        ├── conShape.slnx       # Solution file
        └── conShape/
            ├── Properties/     # Assembly and project settings
            ├── App.config      # Application configuration
            ├── Shape.cs        # Base class
            ├── Circle.cs       # Circle subclass
            ├── Rectangle.cs    # Rectangle subclass
            ├── Square.cs       # Square subclass
            ├── Program.cs      # Entry point
            └── conShape.csproj # Project file
```

## How to Run

1. Open `conShape.slnx` in a Visual Studio version that supports `.slnx`.
2. Press **Ctrl + F5** to build and run.
