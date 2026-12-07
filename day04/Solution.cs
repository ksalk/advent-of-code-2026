var task01_result = await Task01();
Console.WriteLine(task01_result);

var task02_result = await Task02();
Console.WriteLine(task02_result);

async Task<int> Task01(string[]? _input = null)
{
    var inputFileName = "input.txt";
    var input = _input ?? await File.ReadAllLinesAsync(inputFileName);

    var instructionsLengthCounter = 0;

    for (int i = 0; i < input.Length; i++)
    {
        instructionsLengthCounter += CalculateRepeatingInstructionLength(input[i]);
    }

    return instructionsLengthCounter;
}

async Task<int> Task02(string[]? _input = null)
{
    var inputFileName = "input.txt";
    var input = _input ?? await File.ReadAllLinesAsync(inputFileName);
    input = [string.Join("", input)];

    return await Task01(input);
}


int CalculateRepeatingInstructionLength(string input)
{
    var barcodeLength = input.Length;

    for (int j = 1; j < barcodeLength; j++)
    {
        var instructionMatches = true;
        var groupedByPosition = input
            .Select((x, index) => new { x, index })
            .GroupBy(x => x.index % j, x => x.x)
            .ToArray();

        foreach (var group in groupedByPosition)
        {
            var distinct = group.Where(x => x != '?').Distinct();
            if (distinct.Count() > 1)
            {
                instructionMatches = false;
                break;
            }
        }

        if (instructionMatches)
        {
            return j;
        }
    }

    return barcodeLength;
}