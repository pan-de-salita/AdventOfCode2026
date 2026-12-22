Dictionary<string, int> waypoints = new()
{
    { "r", 1 },
    { "o", 2 },
    { "y", 3 },
    { "g", 4 },
    { "b", 5 },
    { "v", 6 },
};

int ComputeDistanceBetweenWaypoints(string last, string next)
{
    if (waypoints[last] >= waypoints[next])
        return waypoints[next] - waypoints[last] + waypoints.Count;

    return waypoints[next] - waypoints[last];
}

int ComputeTotalDistance(string program, string last = "r")
{
    int distance = 0;

    foreach (var next in program)
    {
        string newLast = next.ToString();
        distance += ComputeDistanceBetweenWaypoints(last, newLast);
        last = newLast;
    }
    return distance;
}

string OptimizeProgram(string program, string last = "r") =>
    program
        .CountBy(i => i)
        .OrderByDescending(x => ComputeDistanceBetweenWaypoints(last, x.Key.ToString()))
        .Aggregate("", (acc, curr) => acc + new string(curr.Key, curr.Value));

string program = File.ReadAllText("puzzle_input.txt").Trim();
Console.WriteLine(ComputeTotalDistance(program));
Console.WriteLine(ComputeTotalDistance(OptimizeProgram(program)));
