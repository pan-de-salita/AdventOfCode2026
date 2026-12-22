IEnumerable<string> puzzleInput = File.ReadAllText("puzzle_input.txt")
    .Trim()
    .Split('\n', StringSplitOptions.RemoveEmptyEntries);
char tree = '#';
List<Position> treePositions = ComputeTreePositions(puzzleInput);

List<Position> ComputeTreePositions(IEnumerable<string> puzzleInput)
{
    List<Position> treePositions = new();

    foreach (var (row, y) in puzzleInput.Select((row, i) => (row, i)))
    {
        foreach (var (c, x) in row.Select((c, i) => (c, i)))
        {
            if (c == tree)
                treePositions.Add(new Position(x, y));
        }
    }
    return treePositions;
}

int ComputeSquares(Position anchor, List<Position> otherPositions)
{
    int squares = 0;

    foreach (Position topRight in otherPositions)
    {
        (int, int) dist = (topRight.X - anchor.X, topRight.Y - anchor.Y);
        Position bottomLeft = new(anchor.X - dist.Item2, anchor.Y + dist.Item1);
        Position bottomRight = new(topRight.X - dist.Item2, anchor.Y + dist.Item1 + dist.Item2);

        if (otherPositions.Contains(bottomLeft) && otherPositions.Contains(bottomRight))
            squares++;
    }
    return squares;
}

int totalSquares = 0;
foreach (var (tp, i) in treePositions.Select((tp, i) => (tp, i)))
    totalSquares += ComputeSquares(tp, treePositions.Skip(i + 1).ToList());
Console.WriteLine(totalSquares);

public record Position(int X, int Y);

// int ComputeSquarePart1(Position anchor, List<Position> otherPositions)
// {
//     int squares = 0;

//     foreach (Position topRight in otherPositions)
//     {
//         if (anchor.Y != topRight.Y)
//             break;

//         int dist = topRight.X - anchor.X;
//         Position bottomLeft = new(anchor.X, anchor.Y + dist);
//         Position bottomRight = new(topRight.X, anchor.Y + dist);

//         if (otherPositions.Contains(bottomLeft) && otherPositions.Contains(bottomRight))
//             squares++;
//     }
//     return squares;
// }

// int ComputeSquare(Position anchor, List<Position> posList)
// {
//     List<Position> squarePositions = new();

//     foreach (Position p in posList)
//     {
//         if (p.y != anchor.y)
//             break;

//         Position topRightCandidate = p;

//         int dist = p.x - anchor.x;

//         var bottomLeftCandidates = posList
//             .Where(blc => blc.x == anchor.x && blc.y - anchor.y == dist)
//             .ToList();
//         if (bottomLeftCandidates.Count == 0)
//             continue;
//         Position bottomLeftCandidate = bottomLeftCandidates[0];

//         var bottomRightCandidates = posList
//             .Where(brc => brc.x - bottomLeftCandidate.x == dist && brc.y == bottomLeftCandidate.y)
//             .ToList();
//         if (bottomRightCandidates.Count == 0)
//             continue;
//         var bottomRightCandidate = bottomRightCandidates[0];

//         squarePositions.AddRange(
//             new List<Position> { topRightCandidate, bottomLeftCandidate, bottomRightCandidate }
//         );
//     }

//     if (squarePositions.Count >= 3)
//         return squarePositions.Count / 3;

//     return 0;
// }
