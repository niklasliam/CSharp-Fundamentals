# C# Fundamentals

Four console applications from my first semester, built with C# and .NET 8. I started with a grid-based game and a combat simulator, then explored how to express the same sorting task in three ways and how to make 3D vectors behave like numbers.

## Games

### [Escape Room](Escape%20Room%20V.3.0/Escape%20Room%20V.3.0/Program.cs)

Find the key and reach the door while avoiding enemies. The game tracks the player, enemies, key and door as coordinates on a configurable grid. Press **S** to start, **I** for instructions and **WASD** or the arrow keys to move.

### [Monster Fight Simulator](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Program.cs)

Choose two monsters and follow the fight round by round. [MonsterBase](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/MonsterBase.cs) handles damage, while [Goblin](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Goblin.cs), [Orc](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Orc.cs) and [Vampire](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Vampire.cs) each implement their own attack. Press **S** to start or **G** to open the graveyard.

## Algorithms and math

### [Sorting Algorithms](Sortier-Algorithmen/Sortier-Algorithmen/Program.cs)

Enter your own integers or generate a random list. Compare [bubble sort](Sortier-Algorithmen/Sortier-Algorithmen/BubbleSort.cs), [insertion sort](Sortier-Algorithmen/Sortier-Algorithmen/InsertionSort.cs) and [selection sort](Sortier-Algorithmen/Sortier-Algorithmen/SelectionSort.cs) on the same input.

| Input | Ascending | Descending | Zigzag |
| --- | --- | --- | --- |
| 3, -1, 3, 0, 7 | -1, 0, 3, 3, 7 | 7, 3, 3, 0, -1 | 7, -1, 3, 0, 3 |

Zigzag alternates between the largest and smallest remaining values. The duplicate 3 appears twice.

### [Vector Mathematics](Vektor%20Mathematik/Vektor%20Mathematik/Program.cs)

I implemented a 3D vector type with overloaded operators for addition, subtraction and scalar multiplication. For example, subtracting (2, 0, 2) from (2, 3, 6) gives (0, 3, 4). Its length is 5, which is also the distance between the original points.

## Run locally

Open the corresponding .sln in Visual Studio and press Ctrl+F5, or use the .NET 8 SDK to run one command from the repository root.

~~~powershell
dotnet run --project "Escape Room V.3.0/Escape Room V.3.0"
dotnet run --project "Monster Fight Simulator/Monster Fight Simulator"
dotnet run --project "Sortier-Algorithmen/Sortier-Algorithmen"
dotnet run --project "Vektor Mathematik/Vektor Mathematik"
~~~

## Automated checks

The [check runner](Checks/Program.cs) exercises the original implementations without third-party test packages.

~~~powershell
dotnet run --project Checks -c Release
~~~

The 63 checks cover all three sorting algorithms in three modes, vector operations and damage handling. Empty arrays and single elements are tested directly even though the sorting menu accepts 4 to 20 values. Interactive gameplay and menus require manual testing.

The original coursework includes source comments crediting course material and AI assistance on individual methods. The automated checks were added later during portfolio preparation.
