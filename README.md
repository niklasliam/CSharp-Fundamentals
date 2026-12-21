# C# Fundamentals

Four console applications from my first semester, built with C# and .NET 8. I started with a grid-based game and a combat simulator, then explored how to express the same sorting task in three ways and how to make 3D vectors behave like numbers.

## Games

### [Escape Room](Escape%20Room/Escape%20Room/Program.cs)

Find the key and reach the door while avoiding enemies. The game tracks the player, enemies, key and door as coordinates on a configurable grid. Press **S** to start, **I** for instructions and **WASD** or the arrow keys to move.

![The player, key, enemy and locked exit on the Escape Room grid](docs/media/escape-play.png)

[Main menu](docs/media/escape-menu.png) · [Game instructions and room size rules](docs/media/escape-instructions.png)

### [Monster Fight Simulator](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Program.cs)

Choose two monsters and follow the fight round by round. [MonsterBase](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/MonsterBase.cs) handles damage, while [Goblin](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Goblin.cs), [Orc](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Orc.cs) and [Vampire](Monster%20Fight%20Simulator/Monster%20Fight%20Simulator/Vampire.cs) each implement their own attack. Press **S** to start or **G** to open the graveyard.

![Monster Fight Simulator title screen with two ASCII fighters](docs/media/monster-menu.png)

[Combat rules](docs/media/monster-instructions.png) · [Vampire versus Orc](docs/media/monster-orc.png)

## Algorithms and math

### [Sorting Algorithms](Sortier-Algorithmen/Sortier-Algorithmen/Program.cs)

Enter your own integers or generate a random list. Compare [bubble sort](Sortier-Algorithmen/Sortier-Algorithmen/BubbleSort.cs), [insertion sort](Sortier-Algorithmen/Sortier-Algorithmen/InsertionSort.cs) and [selection sort](Sortier-Algorithmen/Sortier-Algorithmen/SelectionSort.cs) on the same input.

| Input | Ascending | Descending | Zigzag |
| --- | --- | --- | --- |
| 3, -1, 3, 0, 7 | -1, 0, 3, 3, 7 | 7, 3, 3, 0, -1 | 7, -1, 3, 0, 3 |

Zigzag alternates between the largest and smallest remaining values. The duplicate 3 appears twice.

![The zigzag result starts with 4269, then -3457, then 4082 and -2178](docs/media/sort-result.png)

In this run, I chose [16 values](docs/media/sort-size.png), generated a [random list](docs/media/sort-input.png) and selected zigzag from the [sorting menu](docs/media/sort-menu.png). The two largest numbers alternate with the two smallest at the start of the output.

### [Vector Mathematics](Vektor%20Mathematik/Vektor%20Mathematik/Program.cs)

I implemented a 3D vector type with overloaded operators for addition, subtraction and scalar multiplication. For example, subtracting (2, 0, 2) from (2, 3, 6) gives (0, 3, 4). Its length is 5, which is also the distance between the original points.

![The calculator offers six operations for the vector (50, 31, -7)](docs/media/vector-menu.png)

For the [input vector](docs/media/vector-input.png) above, option 5 computes the square root of 3,510. The [result screen](docs/media/vector-length.png) shows a length of approximately 59.245.

## Run locally

Open the corresponding .sln in Visual Studio and press Ctrl+F5, or use the .NET 8 SDK to run one command from the repository root.

~~~powershell
dotnet run --project "Escape Room/Escape Room"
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
