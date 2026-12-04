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

Console.WriteLine(distanceSum);
