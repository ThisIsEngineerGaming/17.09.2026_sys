using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {

        List<int> numbers = new List<int>() { 5, 10, 3, 8, 15, 2 };

        Task<int> minTask = Task.Run(() => FindMin(numbers));
        Task<int> maxTask = Task.Run(() => FindMax(numbers));
        Task<double> avgTask = Task.Run(() => FindAverage(numbers));
        Task<int> sumTask = Task.Run(() => FindSum(numbers));

        await Task.WhenAll(minTask, maxTask, avgTask, sumTask);

        Console.WriteLine("Min: " + minTask.Result);
        Console.WriteLine("Max: " + maxTask.Result);
        Console.WriteLine("Average: " + avgTask.Result);
        Console.WriteLine("Sum: " + sumTask.Result);

        Console.ReadLine();
    }

    static int FindMin(List<int> list)
    {
        int min = list[0];

        foreach (int num in list)
        {
            if (num < min)
            {
                min = num;
            }
        }

        return min;
    }

    static int FindMax(List<int> list)
    {
        int max = list[0];

        foreach (int num in list)
        {
            if (num > max)
            {
                max = num;
            }
        }

        return max;
    }

    static double FindAverage(List<int> list)
    {
        int sum = 0;

        foreach (int num in list)
        {
            sum = sum + num;
        }

        return (double)sum / list.Count;
    }

    static int FindSum(List<int> list)
    {
        int sum = 0;

        foreach (int num in list)
        {
            sum = sum + num;
        }

        return sum;
    }
}