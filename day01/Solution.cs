var inputFileName = "input.txt";
var input = await File.ReadAllLinesAsync(inputFileName);

var firstResult = input
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => int.Parse(x.Key))
    .ToList();

Console.WriteLine("First task result:");
Console.WriteLine(string.Join(" * ", firstResult) + " = " + firstResult[0] * firstResult[1] * firstResult[2]);


var secondResult = input
    .GroupBy(x => x)
    .OrderBy(x => x.Count())
    .Take(3)
    .Select(x => int.Parse(x.Key))
    .ToList();

Console.WriteLine("Second task result:");
Console.WriteLine(string.Join(" * ", secondResult) + " = " + secondResult[0] * secondResult[1] * secondResult[2]);