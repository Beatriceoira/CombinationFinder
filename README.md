# Combination Finder

A C# recursive search program that finds combinations of numbers and operations that produce a specified target value.

The program explores possible sequences starting from `1` and recursively applies transformations until it reaches the target sum.

A 2nd year activity.

## Features

* Recursive combination searching
* Target-based search
* Automatic exploration of possible combinations
* Counts the total number of valid combinations
* Displays each combination that reaches the target
* Uses pruning conditions to limit unnecessary recursion

## Technologies

* **C#**
* **.NET**
* Recursion
* Depth-first search
* Backtracking / state exploration

## How It Works

The program begins with the number `1` and recursively explores two possible operations.

### Negation

The current number can be negated:

```text
n → -n
```

The generated combination records this operation as:

```text
(-1)
```

### Concatenation

If the current number is less than `9`, the next number can be appended to it.

For example:

```text
1 → 12 → 123
```

This allows the program to explore different numerical combinations while searching for the target.

## Example

The program currently searches for:

```text
Target = 100
```

It starts with:

```text
1
```

and recursively explores possible transformations until it finds a combination whose resulting value is `100`.

When a valid combination is found, it is printed to the console.

At the end, the program reports the total number of combinations found:

```text
Total Combinations for sum 100: ...
```

## Algorithm

The core search is implemented using recursion.

At each recursive call, the program checks several conditions:

1. **Target reached**

   * If the current number equals the target, the combination is printed and counted.

2. **Target exceeded**

   * If the current number is greater than the target, that branch is abandoned.

3. **Combination length limit**

   * If the generated combination becomes too long, that branch is abandoned.

4. **Recursive exploration**

   * The program explores the available transformations and continues searching.

This approach is essentially a **depth-first search through a tree of possible numerical states**.

## Project Structure

```text
Combination-Finder/
│
├── CombinationFinder.sln
├── CombinationFinder/
│   ├── CombinationFinder.cs
│   └── CombinationFinder.csproj
│
├── README.md
└── .gitignore
```

## Running the Program

### Using Visual Studio

1. Open the solution in Visual Studio.
2. Build the project.
3. Run the application.
4. The discovered combinations will be displayed in the console.

### Using the .NET CLI

From the project directory:

```bash
dotnet run
```

## Changing the Target

The target value is currently set in `Main`:

```csharp
int target = 100;
```

Changing this value allows the program to search for combinations targeting a different number.

For example:

```csharp
int target = 50;
```

would search for combinations that reach `50`.

## Concepts Demonstrated

This project demonstrates:

* Recursion
* Depth-first search
* Backtracking
* State-space exploration
* Conditional pruning
* Object-oriented programming
* String construction
* Algorithmic problem solving

## Potential Improvements

Future improvements could include:

* Accepting the target value through user input
* Separating combination generation from console output
* Returning combinations as a collection instead of printing them directly
* Adding unit tests
* Improving the pruning strategy
* Supporting configurable operations
* Adding execution statistics
* Measuring runtime and recursive calls
* Preventing duplicate combinations
* Adding a graphical visualization of the search tree

