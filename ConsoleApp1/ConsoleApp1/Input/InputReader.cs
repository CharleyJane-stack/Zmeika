using System;

namespace ConsoleApp1.Input
{
    public class InputReader
    {
        public bool TryReadKey(out ConsoleKey key)
        {
            if (Console.KeyAvailable)
            {
                var info = Console.ReadKey(intercept: true);
                key = info.Key;
                return true;
            }

            key = default;
            return false;
        }
    }
}
