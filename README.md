# Student Grade Management System

A desktop app for student grades built on C# with Avalonia UI.

## Features

- **Manage Grades**: Add and view student grades (0-100) mapped to letter grades (A–F).
- **Search**: Look up student records by name.
- **Statistics**: Calculate average, highest, and lowest grades.
- **Validation**: Prevent duplicate entries, empty fields, and invalid input.

![App screenshot](src/App/Assets/screenshot.png)

## Quick Start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run
```bash
dotnet run --project src/App
```

## Structure

- `src/App/MainWindow.axaml` : UI Layout
- `src/App/MainWindow.axaml.cs` : Logic & event handlers
