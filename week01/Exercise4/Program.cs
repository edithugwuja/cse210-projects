using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        int number = -1;
        int sum = 0;
        double avg = 0;
        int max = 0;
        while (number != 0) 
            {    
                Console.WriteLine("Enter a list of numbers, type 0 when finished.");
                string userResponse = Console.ReadLine();
                number = int.Parse(userResponse);
                if (number != 0)
                {
                    numbers.Add(number);
                }
                
            }
       
        for (int i = 0; i < numbers.Count; i++)
        {
            sum = sum + numbers[i];
            avg = sum / numbers.Count;
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
            else 
            {
                max = max;
            }
        }
        Console.WriteLine($"The sum is: {sum}");
        Console.WriteLine($"The average is: {avg}");
        Console.WriteLine($"The maximum number is: {max}");
    }
}