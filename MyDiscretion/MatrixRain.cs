using System;
using System.Threading;

namespace MatrixDigitalRain
{
    class Program
    {
        static int width;
        static int height;
        static int[] yPositions;
        static Random rand = new Random();

        static void Main(string[] args)
        {
            Console.Title = "Matrix Themed C# App";
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.CursorVisible = false;
            
            try 
            {
                width = Console.WindowWidth;
                height = Console.WindowHeight;
            }
            catch 
            {
                width = 80;
                height = 24;
            }

            yPositions = new int[width];

            for (int i = 0; i < width; i++)
            {
                yPositions[i] = rand.Next(height);
            }

            Console.Clear();

            while (!Console.KeyAvailable)
            {
                MatrixEffect();
                Thread.Sleep(30);
            }
        }

        static void MatrixEffect()
        {
            for (int x = 0; x < width; ++x)
            {
                // Draw a random character in white at the leading edge
                Console.ForegroundColor = ConsoleColor.White;
                try {
                    Console.SetCursorPosition(x, yPositions[x]);
                    Console.Write(GetRandomChar());
                } catch {}

                // Change the previously drawn character to dark green
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                int prevY = yPositions[x] - 1;
                if (prevY < 0) prevY = height - 1;
                try {
                    Console.SetCursorPosition(x, prevY);
                    Console.Write(GetRandomChar());
                } catch {}

                // Erase the tail
                int tailY = yPositions[x] - 15;
                if (tailY < 0) tailY = height + tailY;
                
                try {
                    Console.SetCursorPosition(x, tailY);
                    Console.Write(' ');
                } catch { } // Catch out of bounds

                // Move down
                yPositions[x]++;
                
                // Randomly reset position to top or if it hits bottom
                if (yPositions[x] >= height || rand.Next(1, 100) == 1)
                {
                    yPositions[x] = 0;
                }
            }
        }

        static char GetRandomChar()
        {
            // Characters in matrix rain: ASCII 33 to 126
            return (char)rand.Next(33, 126);
        }
    }
}
