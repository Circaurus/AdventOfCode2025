using System;
using System.Collections.Generic;
using System.ComponentModel;

public class Program
{
    static void Main()
    {
        string filePath = ".\\input1.txt";
        string[] rotations = File.ReadAllLines(filePath);

        int currentPos = 50;
        int passChars = 0;
        
        

        foreach (string rot in rotations)
        {
            char direction = rot[0];
            int distance = Convert.ToInt32(rot[1..]);

            if (direction == 'L') {distance *= -1;}

            int zeroThresh = currentPos * -1;
            int hundredThresh = currentPos != 0 ? (100 - Math.Abs(currentPos)) * Math.Sign(currentPos) : 100 * Math.Sign(distance);
        

            if (PassesThresh(distance, zeroThresh))
            {
                int turnCount = GetTurns(distance, currentPos, zeroThresh);
                passChars += turnCount;
                Console.Write($"Passing a char going toward zero by {distance}\nAdded {turnCount} To Answer\n");
            }
            else if (PassesThresh(distance, hundredThresh))
            {
                int turnCount = GetTurns(distance, currentPos, hundredThresh);
                passChars += turnCount;
                Console.Write($"Passing a char going toward 100 by {distance}\nAdded {turnCount} To Answer\n");
            }

            if (currentPos + distance < 0)
            {
                currentPos = 100 - (Math.Abs(currentPos + distance) % 100);
            }
            else
            {
                currentPos += distance;
            }
            currentPos = (Math.Abs(currentPos % 100) + 100) % 100;

            Console.Write($"Adding {distance} to get to {currentPos}\n");
        }

        Console.Write($"Answer is {passChars}");

    }

    static int GetTurns(int distance, int pos, int thresh)
    {
        int turnOffset = 0;
        if (Math.Abs(distance) % 100 >= Math.Abs(thresh)) {turnOffset = Math.Abs(Math.Sign(pos));} else {turnOffset = 0;}
        return Math.Abs(distance)/100 + turnOffset;
    }
    static bool PassesThresh(int distance, int threshold)
    {
        return Math.Sign(distance) == Math.Sign(threshold) && Math.Abs(distance) >= Math.Abs(threshold);
    }
}
