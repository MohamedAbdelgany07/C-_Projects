# Multiplication Time Table (C#)

An interactive C# console application that generates the multiplication table (from 1 to 10) for any number entered by the user.

---

## Overview
- Prompts the user to enter an integer.
- Prints the multiplication table from `1` to `10` for that number.
- Runs in a continuous loop until the user types `done` to exit.

## Implementation Highlights
- Uses `using static System.Console;` for cleaner console input/output calls.
- Uses a `while (true)` loop paired with a `for` loop to repeat calculations on demand.
- Formats output cleanly using **string interpolation** (`$"{i} * {number} = {i * number}"`).

## How to Run
1. Open the project folder in **Visual Studio** or a **Terminal**.
2. Run the project using:
   ```bash
   dotnet run
