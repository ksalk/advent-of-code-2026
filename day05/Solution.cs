var task01_result = await Task01();
Console.WriteLine(task01_result);

var task02_result = await Task02();
Console.WriteLine(task02_result);

async Task<int> Task01()
{
    var inputFileName = "input.txt";
    var input = await File.ReadAllTextAsync(inputFileName);
    input = input.Trim();

    var buttons = input
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(x => x[1..^1])
        .ToArray();

    Console.WriteLine($"Buttons " + string.Join(",", buttons));

    var visited = new List<(int node, int level)>();

    PushButtons(buttons, visited, 0, 3);

    var sum = visited.Select(x => x.node).Distinct().Sum();
    Console.WriteLine(string.Join(",", visited.Select(x => x.node).OrderBy(x => x)));
    return sum;
}

void PushButtons(string[] buttons, List<(int node, int level)> visited, int from, int level)
{

    visited.Add((from, level));

    // if reached 3 buttons, stop
    if(level == 0)
        return;


    foreach(var button in buttons)
    {
        int next;
        // PUSH BUTTON
        if(button == "bksp")
        {
            next = from / 10;
        }
        else if(button == "oct")
        {
            next = int.Parse(Convert.ToString(from, 8));
        }
        else if(button.Contains("->"))
        {
            var values = button.Split("->").ToArray();
            var fromString = from.ToString();
            next = int.Parse(fromString.Replace(values[0], values[1]));
        }
        else if(button.Contains("*"))
        {
            var multiplier = int.Parse(button[1..]);
            next = from * multiplier;
        }
        else if(button.Contains("/"))
        {
            var divider = int.Parse(button[1..]);
            next = from / divider;
        }
        else
        {
            next = from * 10 + int.Parse(button);
        }

        // if already on visited list then stop
        if(visited.Any(x => x.node == next && x.level >= level))
            continue;

        PushButtons(buttons, visited, next, level - 1);
    }
}

async Task<int> Task02()
{
    var inputFileName = "input.txt";
    var input = await File.ReadAllTextAsync(inputFileName);
    input = input.Trim();

    var buttons = input
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(x => x[1..^1])
        .ToArray();

    Console.WriteLine($"Buttons " + string.Join(",", buttons));

    var visited = new List<int>();

    PushButtons2(buttons, visited, 0);

    var sum = visited.Distinct().Sum();
    //Console.WriteLine(string.Join(",", visited.OrderBy(x => x)));
    Console.WriteLine(visited.Distinct().Count());
    return sum;
}

void PushButtons2(string[] buttons, List<int> visited, int from)
{
    visited.Add(from);

    foreach(var button in buttons)
    {
        int next;

        // PUSH BUTTON
        if(button == "bksp")
        {
            next = from / 10;
        }
        else if(button == "oct")
        {
            var newValue = int.Parse(Convert.ToString(from, 8));
            next = newValue > 9999 ? from : newValue;
        }
        else if(button.Contains("->"))
        {
            var values = button.Split("->").ToArray();
            var fromString = from.ToString();
            next = int.Parse(fromString.Replace(values[0], values[1]));
        }
        else if(button.Contains("*"))
        {
            var multiplier = int.Parse(button[1..]);
            var newValue = from * multiplier;
            next = newValue > 9999 ? from : newValue;
        }
        else if(button.Contains("/"))
        {
            var divider = int.Parse(button[1..]);
            next = from / divider;
        }
        else
        {
            var newValue = from * 10 + int.Parse(button);
            next = newValue > 9999 ? from : newValue;
        }

        // if already on visited list then stop
        if(visited.Any(x => x == next))
            continue;

        PushButtons2(buttons, visited, next);
    }
}