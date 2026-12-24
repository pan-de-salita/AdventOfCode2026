List<string> lines = new()
{
    string.Join("", File.ReadAllText("puzzle_input.txt").Replace("\n", "")),
};
Console.WriteLine($"ANSWER: {lines.Sum(ShortestPeriod)}");

static int ShortestPeriod(string barcode)
{
    for (int p = 1; p < barcode.Length; p++)
    {
        if (Fits(barcode, p))
            return p;
    }
    return barcode.Length; // the whole barcode always works as its own pattern
}

static bool Fits(string barcode, int p)
{
    // r: the set of positions spaced p apart that share a remainder
    for (int r = 0; r < p; r++)
    {
        // if a barcode is a length-p pattern repeated, then position j always uses
        // pattern character j % p. so every position with the same remainder r must
        // hold the same color. that gives a simple test:
        //
        // a length p works exactly when, for every remainder r from 0 to p - 1, the
        // positions r, r+p, r+2p, ... contain at most one distinct non-? color.
        char seen = '?'; // the first eal color found in the current group
        for (int j = r; j < barcode.Length; j += p) // j stands for the position in the barcode
        {
            char c = barcode[j];
            if (c == '?')
                continue;
            if (seen == '?')
                seen = c;
            else if (c != seen)
                return false;
        }
    }
    return true;
}

// string[] puzzleInput = File.ReadAllText("puzzle_input.txt")
//     .Split('\n', StringSplitOptions.RemoveEmptyEntries);

// List<string> instructions = new();
// foreach (string barcode in puzzleInput)
// {
//     if (barcode.All(color => color == '?'))
//         instructions.Add("r");
//     else if (barcode.Length == 1)
//         instructions.Add(barcode);
//     else
//         instructions.Add(ComputeInstruction(barcode));
// }
// Console.WriteLine(instructions.Aggregate(0, (acc, curr) => acc + curr.Length));

// string ComputeInstruction(string barcode)
// {
//     List<string> instructions = new();
//     IEnumerable<int> questionMarkIndices = barcode
//         .Select((color, i) => (color, i))
//         .Where(item => item.color == '?')
//         .Select(item => item.i);
//     IEnumerable<string> distinctColors = barcode
//         .Where(color => color != '?')
//         .Select(color => color.ToString())
//         .Distinct();

//     List<string> testInstructions = [.. distinctColors];
//     int i = 0;
//     bool hit = false;
//     while (testInstructions.Last().Length < barcode.Length)
//     {
//         if (hit == true)
//             break;

//         testInstructions =
//         [
//             .. testInstructions,
//             .. distinctColors.SelectMany(dc =>
//                 testInstructions
//                     .TakeLast((int)Math.Pow((double)distinctColors.Count(), (double)i + 1))
//                     .Select(ti => ti + dc)
//             ),
//         ];
//         i++;

//         foreach (string ti in testInstructions)
//         {
//             string testBarcode = "";

//             while (testBarcode.Length < barcode.Length)
//             {
//                 testBarcode += ti;

//                 if (testBarcode.Length > barcode.Length)
//                     testBarcode = testBarcode[0..barcode.Length];
//             }

//             if (
//                 string.Join(
//                     "",
//                     testBarcode.Select((tc, i) => questionMarkIndices.Contains(i) ? '?' : tc)
//                 ) == barcode
//             )
//             {
//                 instructions.Add(ti);
//                 hit = true;
//             }
//         }
//     }

//     return instructions.MinBy(i => i.Length) ?? "";
// }

// string ComputeInstruction(string barcode)
// {
//     string instruction = "";
//     string testInstruction = "";

//     foreach (char color in barcode)
//     {
//         string testBarcode = "";
//         testInstruction += char.ToString(color);

//         while (testBarcode.Length < barcode.Length)
//         {
//             testBarcode += testInstruction;

//             if (testBarcode.Length > barcode.Length)
//                 testBarcode = testBarcode[0..barcode.Length];
//         }

//         if (testBarcode == barcode)
//         {
//             instruction = testInstruction;
//             break;
//         }
//     }
//     return instruction;
// }

// foreach (char color in barcode)
// {
//     if (color != '?')
//         testInstructions =
//         [
//             .. testInstructions,
//             .. testInstructions.Select(instruction => instruction + color.ToString()),
//         ];
//     else
//         testInstructions =
//         [
//             .. testInstructions,
//             .. testInstructions.SelectMany(instruction =>
//                 distinctColors.Select(dc => instruction + dc)
//             ),
//         ];
// }
