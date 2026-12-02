# Arithmetic Challenge (C#)

An interactive C# console quiz that asks the user to solve arithmetic problems based on two numbers and a chosen operator.

---

## Overview
- Prompts the user for two integers and an operator (`+`, `-`, `*`, `/`, or `%`).
- Computes the expected result and quizzes the user on the answer.
- Loops until the user enters the correct answer, and prevents division or modulo by zero.

## Implementation Highlights
- Uses a `switch` statement to handle arithmetic operations (`+`, `-`, `*`, `/`, `%`) and invalid operator input.
- Uses `while` loops to repeatedly prompt the user until they provide the right answer.
- Guards against division/modulo by zero (`second == 0`) before evaluating `/` or `%`.
- Uses `using static System.Console;` and string interpolation for clean console interaction.

## How to Run
1. Open the project folder (`Arithmetic_Challenge`) in **Visual Studio** or a **Terminal**.
2. Run the project using:
   ```bash
   dotnet run
