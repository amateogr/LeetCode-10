public class Solution
{
    private readonly int m;
    private readonly int n;
    private readonly Dictionary<int, int> map;
    private readonly Random rng;
    private int total;

    public Solution(int m, int n)
    {
        this.m = m;
        this.n = n;
        this.total = m * n;
        this.map = new Dictionary<int, int>();
        this.rng = new Random();
    }

    public int[] Flip()
    {
        int r = rng.Next(total--);
        int x = map.TryGetValue(r, out int mappedR) ? mappedR : r;
        map[r] = map.TryGetValue(total, out int mappedLast) ? mappedLast : total;
        return new int[] { x / n, x % n };
    }

    public void Reset()
    {
        total = m * n;
        map.Clear();
    }
}
