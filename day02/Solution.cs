var task01_result = await Task01();
Console.WriteLine(task01_result);

var task02_result = await Task02();
Console.WriteLine(task02_result);

async Task<int> Task01()
{
    var inputFileName = "input.txt";
    var input = (await File.ReadAllTextAsync(inputFileName)).Trim();

    var dictionary = new Dictionary<char, int>()
    {
        { 'r', 1 },
        { 'o', 2 },
        { 'y', 3 },
        { 'g', 4 },
        { 'b', 5 },
        { 'v', 6 }
    };

    var distanceSum = 0;
    var currentPosition = 'r';

    for(int i = 0 ; i < input.Length ; i++)
    {
        var stepDistance = dictionary[input[i]] - dictionary[currentPosition];
        if (stepDistance < 1)
            stepDistance += 6;
        
        distanceSum += stepDistance;
        currentPosition = input[i];
    }

    return distanceSum;
}

async Task<int> Task02()
{
    var inputFileName = "input.txt";
    var input = (await File.ReadAllTextAsync(inputFileName)).Trim();

    var dictionary = new Dictionary<char, int>()
    {
        { 'r', 6 },
        { 'v', 5 },
        { 'b', 4 },
        { 'g', 3 },
        { 'y', 2 },
        { 'o', 1 }
    };

    var counter = new Dictionary<char, int>()
    {
        { 'r', 0 },
        { 'o', 0 },
        { 'y', 0 },
        { 'g', 0 },
        { 'b', 0 },
        { 'v', 0 }
    }; 


    var distanceSum = 0;
    var currentPosition = 'r';
    var programLength = input.Length;

    for(int i = 0 ; i < programLength ; i++)
    {
        counter[input[i]]++;
    }

    foreach(var instruction in dictionary)
    {
        distanceSum += 6 * counter[instruction.Key];
        distanceSum -= dictionary[currentPosition] - dictionary[instruction.Key];
        currentPosition = instruction.Key;
    }

    return distanceSum;
}
