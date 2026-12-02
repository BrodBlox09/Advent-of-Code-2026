using System;
using System.Collections.Generic;
using System.Text;

namespace day2
{
    public static class Part1
    {
        public static int GetAnswer(string input)
        {
            const string pattern = "roygbv";
            int size = pattern.Length;

            int loc = 0;

            for (int i = 0; i < input.Length; i++)
            {
                int patternLoc = pattern.IndexOf(input[i]);
                int modLoc = loc % size;
                if (patternLoc <= modLoc) patternLoc += size;
                loc += patternLoc - modLoc;
            }

            return loc;
        }
    }
}
