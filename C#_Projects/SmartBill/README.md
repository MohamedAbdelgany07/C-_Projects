# SmartBill (C#)

A C# console application that calculates meal totals, tip amounts, and how much each person owes when splitting a bill.

---

## Overview
- Prompts the user for the meal price, number of people, and tip percentage.
- Calculates the tip amount, total bill (meal + tip), and each person's share.
- Displays a clear breakdown of all calculated values in the console.

## Implementation Highlights
- Uses `decimal` for monetary values and tip calculations to maintain financial precision.
- Uses `int.Parse` and `decimal.Parse` to convert user console input into numeric types.
- Uses a `const string` for the welcome greeting.

## How to Run
1. Open the project folder in **Visual Studio** or a **Terminal**.
2. Run the project using:
   ```bash
   dotnet run
