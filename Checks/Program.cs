using Monster_Fight_Simulator;
using Sortier_Algorithmen;
using Vektor_Mathematik;

internal static class Checks
{
    static int passed;

    static void Check(bool success, string label)
    {
        if (!success) throw new InvalidOperationException(label);
        passed++;
    }

    static string Capture(Action action)
    {
        var original = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            action();
            return buffer.ToString().Trim();
        }
        finally { Console.SetOut(original); }
    }

    static void TestSort(string name, Action<int[]> ascending, Action<int[]> descending, Action<int[]> zigzag)
    {
        int[][] cases = [[], [5], [1, 2, 3], [4, 3, 2, 1], [3, -1, 3, 0, 7], [5, 5, 5, 5]];
        foreach (var input in cases)
        {
            var sorted = input.Order().ToArray();
            var label = $"{name} [{string.Join(", ", input)}]";
            var values = input.ToArray();
            ascending(values);
            Check(values.SequenceEqual(sorted), label + " ascending");
            values = input.ToArray();
            descending(values);
            Check(values.SequenceEqual(sorted.Reverse()), label + " descending");
            var expected = sorted.Select((_, i) => i % 2 == 0 ? sorted[^(1 + i / 2)] : sorted[i / 2]);
            Check(Capture(() => zigzag(input.ToArray())) == string.Join(" ", expected), label + " zigzag");
        }
    }

    static void Main()
    {
        TestSort("Bubble", BubbleSort.SortLowToHigh, BubbleSort.SortHighToLow, BubbleSort.SortZigZag);
        TestSort("Selection", SelectionSort.SortLowToHigh, SelectionSort.SortHighToLow, SelectionSort.SortZigZag);
        TestSort("Insertion", InsertionSort.SortLowToHigh, InsertionSort.SortHighToLow, InsertionSort.SortZigZag);

        var a = new VectorStruct(2, 3, 6);
        var b = new VectorStruct(2, 0, 2);
        Check(a.Length() == 7, "length");
        Check(a.LengthSquared() == 49, "squared length");
        Check(a.Distance(b) == 5 && VectorStruct.Distance(b, a) == 5, "distance");
        Check((a + b).Equals(new VectorStruct(4, 3, 8)), "addition");
        Check((a - b).Equals(new VectorStruct(0, 3, 4)), "subtraction");
        Check((b * -2).Equals(new VectorStruct(-4, 0, -4)), "scaling");

        var target = new Goblin("Goblin", 20, 2, 1, 1);
        Capture(() => target.TakeDamage(4));
        Check(target.HP == 16, "damage");
        Capture(() => target.TakeDamage(0));
        Check(target.HP == 16, "zero damage");
        Capture(() => target.TakeDamage(-5));
        Check(target.HP == 16, "negative damage");
        Console.WriteLine($"{passed} checks passed.");
    }
}
