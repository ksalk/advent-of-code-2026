using System.Reflection.Metadata;

var task01_result = await Task01();
Console.WriteLine(task01_result);

// var task02_result = await Task02();
// Console.WriteLine(task02_result);

async Task<int> Task01()
{
    var inputFileName = "input.txt";
    var input = await File.ReadAllLinesAsync(inputFileName);

    var connections = new Dictionary<int, List<int>>();
    foreach(var line in input)
    {
        var values = line.Split("-").ToArray();
        var leftValue = int.Parse(values[0]);
        var rightValues = values[1].Split(",").Select(int.Parse).ToList();

        if(connections.ContainsKey(leftValue))
            connections[leftValue].AddRange(rightValues);
        else
            connections.Add(leftValue, rightValues);

        foreach(var value in rightValues)
        {
            if(connections.ContainsKey(value))
                connections[value].Add(leftValue);
            else
                connections.Add(value, [ leftValue ]);
        }
    }

    var currentLayer = connections.Where(x => x.Value.Count < 4).Select(x => x.Key).ToList();
    var visited = currentLayer.ToHashSet();

    var counts = connections.GroupBy(x => x.Value.Count).ToArray();

    var middle = -1;
    while(visited.Count < connections.Count)
    {
        var nextLayer = connections
            .Where(x => currentLayer.Contains(x.Key))
            .SelectMany(x => x.Value)
            .Where(x => !visited.Contains(x))
            .Distinct()
            .ToList();

        if(nextLayer.Count == 1)
        {
            middle = nextLayer.Single();
            break;
        }

        foreach(var node in nextLayer)
            visited.Add(node);

        currentLayer = nextLayer;
    }
    
    return middle;
}
