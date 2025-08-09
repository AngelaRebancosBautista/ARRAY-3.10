using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] heights = new int[6];

            Console.WriteLine("Enter the heights of 6 people in cm");

            for (int i = 0; i < 6; i++)
            {
                Console.Write($"Height {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out heights[i]) || heights[i] < 0)
                {
                    Console.WriteLine("Invalid input.");
                    Console.Write($"Height {i + 1}: ");
                }
            }

            int shortCount = 0;
            int averageCount = 0;
            int tallCount = 0;

            foreach (int height in heights)
            {
                if (height < 150)
                {
                    shortCount++;
                }
                else if (height >= 150 && height <= 170)
                {
                    averageCount++;
                }
                else
                {
                    tallCount++;
                }
            }
            Console.WriteLine("\nHeight Classification Results");
            Console.WriteLine($"Short (<150 cm): {shortCount}");
            Console.WriteLine($"Average (150–170 cm): {averageCount}");
            Console.WriteLine($"Tall (>170 cm): {tallCount}");
        }
    }
}

    
            
        
    

    
        
