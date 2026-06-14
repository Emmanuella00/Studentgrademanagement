# Student Grade Management System (C#)

A console-launched **Windows Forms** desktop application for managing student
records and grades. Built in C#.

## Features

- **Add a student** — type a name and grade; stored in a `Dictionary<string, int>`.
- **Display all students** — lists everyone, sorted highest grade first, with a count.
- **Search** — find a student by name and show their grade, or a clear "not found" message.
- **Statistics** — average grade, plus highest and lowest grades using `Max()` and `Min()`.
- **Letter-grade categories** — each grade is mapped to an A–F category using an `enum`.
- **Error handling** — invalid grades, empty names, duplicates, and missing students are
  all handled gracefully with on-screen messages instead of crashes.

## How it is built

| File | Responsibility |
|------|----------------|
| `Program.cs` | Entry point. Starts Windows Forms and opens the window. |
| `MainForm.cs` | The graphical interface: text boxes, buttons, and output. |
| `GradeManager.cs` | Core logic: the dictionary and all operations on it. |
| `GradeCategory.cs` | `enum` for the A–F grade bands. |
| `GradeStatistics.cs` | `struct` bundling average, highest, and lowest. |

## Requirements

- Windows 10 or 11
- [.NET 7 SDK](https://dotnet.microsoft.com/download) (includes the desktop runtime)

## How to run

1. Open a terminal in the project folder (the folder containing
   `StudentGradeManagement.csproj`).
2. Restore and run:

   ```bash
   dotnet run
   ```

   The window will open. Alternatively, open the folder in Visual Studio or
   VS Code and press Run.

## How to use

1. Type a **name** and a **grade** (0–100), then click **Add Student**.
2. Click **Display All** to see everyone.
3. Type a name in **Search name** and click **Search**.
4. Click **Average / High / Low** to see the statistics.
5. Try entering bad input (a letter for a grade, a duplicate name, a blank
   name, or searching for someone who isn't there) to see the error handling.

## Concepts demonstrated

Data structures (`Dictionary`), control flow (`if`/`else`, `foreach`, `switch`),
functions/methods, exception handling (`try`/`catch`, `int.TryParse`),
a `struct`, an `enum`, and LINQ (`Average`, `Max`, `Min`, `OrderByDescending`).
