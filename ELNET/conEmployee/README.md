# conEmployee

A C# console application demonstrating Object-Oriented Programming (OOP) concepts, such as inheritance, encapsulation and polymorphism, using different employee types.

## Overview

Shared employee properties are kept in a base class, with specialized logic in derived classes.

| File | Description |
|------|-------------|
| `Employee.cs` | Base class with common employee attributes and methods |
| `CommissionEmployee.cs` | Subclass for employees paid by commission |
| `HourlyEmployee.cs` | Subclass for employees paid by the hour |
| `Program.cs` | Entry point that runs and tests the classes in the console |

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework console application
- **IDE:** Visual Studio (`.slnx` solution format)

## Project Structure

```text
ELNET/
└── conEmployee/
    ├── conEmployee.slnx          # Solution file
    └── conEmployee/
        ├── Properties/           # Assembly and project settings
        ├── App.config            # Application configuration
        ├── Employee.cs           # Base class
        ├── CommissionEmployee.cs # Commission-based subclass
        ├── HourlyEmployee.cs     # Hourly-rate subclass
        ├── Program.cs            # Entry point
        └── conEmployee.csproj    # Project file
```

## How to Run

1. Open `conEmployee.slnx` in a Visual Studio version that supports `.slnx`.
2. Press **Ctrl + F5** to build and run.
