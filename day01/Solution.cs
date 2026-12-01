var inputFileName = "input.txt";
var input = await File.ReadAllLinesAsync(inputFileName);

// LINQ
var linqResult = input
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => int.Parse(x.Key))
    .ToList();

Console.WriteLine("LINQ result:");
Console.WriteLine(string.Join(" * ", linqResult) + " = " + linqResult[0] * linqResult[1] * linqResult[2]);