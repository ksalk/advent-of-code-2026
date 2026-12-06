var task01_result = await Task01();
Console.WriteLine(task01_result);

var task02_result = await Task02();
Console.WriteLine(task02_result);

async Task<int> Task01()
{
    var inputFileName = "input.txt";
    var forest = await File.ReadAllLinesAsync(inputFileName);
    const char tree = '#';

    var rowNumber = forest.Length;
    var colNumber = forest[0].Length;

    var squaresCount = 0;

    for (int i = 0; i < rowNumber; i++)
    {
        for (int j = 0; j < colNumber; j++)
        {
            if (forest[i][j] == tree)
            {
                for (int d = 1; i + d < rowNumber && j + d < colNumber; d++)
                {
                    if (forest[i + d][j] == tree &&
                       forest[i][j + d] == tree &&
                       forest[i + d][j + d] == tree)
                    {
                        squaresCount++;
                    }
                }
            }
        }
    }

    return squaresCount;
}

async Task<int> Task02()
{
    var inputFileName = "input.txt";
    var forest = await File.ReadAllLinesAsync(inputFileName);
    const char tree = '#';

    var rowNumber = forest.Length;
    var colNumber = forest[0].Length;

    var squaresCount = 0;

    for (int i = 0; i < rowNumber; i++)
    {
        for (int j = 0; j < colNumber; j++)
        {
            for (int d = 1; i + d < rowNumber && j + d < colNumber; d++)
            {
                for (int shift = 0; shift < d; shift++)
                {
                    if (forest[i][j + shift] == tree && 
                        forest[i + d - shift][j] == tree &&
                        forest[i + shift][j + d] == tree &&
                        forest[i + d][j + d - shift] == tree)
                    {
                        squaresCount++;
                    }
                }
            }
        }
    }

    return squaresCount;
}