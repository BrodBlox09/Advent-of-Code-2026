using System;
using System.Collections.Generic;
using System.Text;

namespace day2
{
    public static class Part2
    {
        public static int GetAnswer(string input)
        {
            const string optimalLengthPattern = "rvbgyo";

            List<char> inputList = input.ToCharArray().ToList();
            inputList.Sort((a, b) => optimalLengthPattern.IndexOf(a).CompareTo(optimalLengthPattern.IndexOf(b)));

            string optimalInput = new string(inputList.ToArray());

            return Part1.GetAnswer(optimalInput);
        }
    }
}
