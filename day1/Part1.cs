static class Part1
{
    public static int GetAnswer()
    {
        List<int> input = File.ReadAllLines("input.txt").Select(int.Parse).ToList();
        Dictionary<int, int> heat = input.GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());
        List<int> highestThree = heat.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();

        int ans = highestThree.Aggregate((a, b) => a * b);

        return ans;
    }
}