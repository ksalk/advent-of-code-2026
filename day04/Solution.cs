// await AssertTask01();
// return;

var task01_result = await Task01();
Console.WriteLine(task01_result);

//TODO: gather all known fragments (maybe > 1 char) to quickly fail instruction
async Task<int> Task01(string[]? _input = null)
{
    var inputFileName = "input.txt";
    var input = _input ?? await File.ReadAllLinesAsync(inputFileName);
    
    var dictionary = new Dictionary<int, char>()
    {
        { 0, 'r' },
        { 1, 'o' },
        { 2, 'y' },
        { 3, 'g' },
        { 4, 'b' },
        { 5, 'v' }
    };

    var instructionsLengthCounter = 0;

    for(int i = 0 ; i < input.Length ; i++)
    {
        var barcodeLength = input[i].Length;
        var instructionMatches = true;
        for(int j = 1 ; j < barcodeLength ; j++)
        {
            var maxNumber = Math.Pow(6, j);
            for(int q = 0 ; q < maxNumber ; q++)
            {
                // generate instruction for q in base-6
                var instruction = string.Empty;
                var temp = q;
                do
                {
                    var remainder = temp % 6;
                    instruction = dictionary[remainder] + instruction;
                    temp /= 6;
                } while (temp > 0);

                instruction = instruction.PadLeft(j, dictionary[0]);

                var instructionLength = instruction.Length;
                instructionMatches = true;
                for(int k = 0 ; k < barcodeLength ; k++)
                {
                    if(input[i][k] == '?')
                        continue;
                    
                    if(input[i][k] != instruction[k % instructionLength])
                    {
                        instructionMatches = false;
                        break;
                    }
                }

                if(instructionMatches)
                {
                    instructionsLengthCounter += instructionLength;
                    break;
                }                    
            }

            if(instructionMatches)
                break;
        }

        if(!instructionMatches)
            instructionsLengthCounter += barcodeLength;
    }

    return instructionsLengthCounter;
}

async Task<int> Task02(string[]? _input = null)
{
    var inputFileName = "input.txt";
    var input = _input ?? await File.ReadAllLinesAsync(inputFileName);
    input = [ string.Join("", input) ];
    
    var dictionary = new Dictionary<int, char>()
    {
        { 0, 'r' },
        { 1, 'o' },
        { 2, 'y' },
        { 3, 'g' },
        { 4, 'b' },
        { 5, 'v' }
    };

    var instructionsLengthCounter = 0;

    for(int i = 0 ; i < input.Length ; i++)
    {
        var barcodeLength = input[i].Length;
        var instructionMatches = true;
        for(int j = 1 ; j < barcodeLength ; j++)
        {
            var maxNumber = Math.Pow(6, j);
            for(int q = 0 ; q < maxNumber ; q++)
            {
                // generate instruction for q in base-6
                var instruction = string.Empty;
                var temp = q;
                do
                {
                    var remainder = temp % 6;
                    instruction = dictionary[remainder] + instruction;
                    temp /= 6;
                } while (temp > 0);

                instruction = instruction.PadLeft(j, dictionary[0]);

                var instructionLength = instruction.Length;
                instructionMatches = true;
                for(int k = 0 ; k < barcodeLength ; k++)
                {
                    if(input[i][k] == '?')
                        continue;
                    
                    if(input[i][k] != instruction[k % instructionLength])
                    {
                        instructionMatches = false;
                        break;
                    }
                }

                if(instructionMatches)
                {
                    instructionsLengthCounter += instructionLength;
                    break;
                }                    
            }

            if(instructionMatches)
                break;
        }

        if(!instructionMatches)
            instructionsLengthCounter += barcodeLength;
    }

    return instructionsLengthCounter;
}

async Task<bool> AssertTask01()
{
     await AssertSingleTask01("rgbrgbrgbr", 3);
     await AssertSingleTask01("?rv", 2);
     await AssertSingleTask01("o??v???y", 5);
     await AssertSingleTask01("??bg?v??", 4);
     await AssertSingleTask01("??b?????", 1);
     await AssertSingleTask01("???", 1);

    return true;
}

async Task<bool> AssertSingleTask01(string input, int expectedLength)
{
    Console.WriteLine($"Asserting {input}");
    var result = await Task01([input]);
    Console.WriteLine($"For {input} it should be {expectedLength}, was {result}");
    return result == expectedLength;
}