using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class CombinationFinder
{
    private int targetSum;

    public CombinationFinder(int targetSum)
    {
        this.targetSum = targetSum;
    }
    public int FindCombinations(int currentNumber, string currentCombination)
    {
        int count = 0;

        if(currentNumber == targetSum)
        {
            Console.WriteLine(currentCombination);
            return 1;
        }
        if(currentNumber > targetSum || currentCombination.Length > targetSum.ToString().Length + 2)
        {
            return 0;
        }
        count += FindCombinations(currentNumber - currentNumber * 2, "(" + currentCombination + ")(-1)");
        if (currentNumber < 9)
        {
            count += FindCombinations(currentNumber + (currentNumber + 1) * 10, currentCombination + (currentNumber + 1));
        }
        return count;
    }
    public static void Main(string[] args)
    {
        int target = 100;
        CombinationFinder finder = new CombinationFinder(target);
        int totalCombinations = finder.FindCombinations(1, "1");

        Console.WriteLine($"Total Combinations for sum {target}: {totalCombinations}");
    }
}