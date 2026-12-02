var inputPath = "./Day_1/input.txt";
string[] input = File.ReadAllLines(inputPath);

int[,] inputCount = new int[2,3];


for (int i = 0; i < input.Length; i++)
{
    bool looked = false;
    int currentNumber = Convert.ToInt32(input[i]);
    for (int j = 0; j < inputCount.GetLength(0); j++)
    {
        if(inputCount[0,j] == currentNumber)
        {
            looked = true;
        }
    }
    if (looked == false)
    {
        int count = 0;
        for (int j = 0; j < input.Length; j++)
        {
            if (currentNumber == Convert.ToInt32(input[j]))
            {
                count++;
            }
        }
        for (int j = 0; j < inputCount.GetLength(1); j++)
        {
            if(count > inputCount[1,j])
            {
                inputCount[1,j] = count;
                inputCount[0,j] = currentNumber;
                count = 0;
            }
        }
    }
}
Console.WriteLine("number 1: {0}, count {1}", inputCount[0,0], inputCount[1,0]);
Console.WriteLine("number 2: {0}, count {1}", inputCount[0,1], inputCount[1,1]);
Console.WriteLine("number 3: {0}, count {1}", inputCount[0,2], inputCount[1,2]);

Console.WriteLine("Multiply them together is {0}", inputCount[0,0] * inputCount[0,1] * inputCount[0,2]);