public class Solution
{
    private readonly int n;
    private readonly int capacity;
    private readonly Random rng = new Random();
    private Dictionary<int, int> map;
    private int total;

    public Solution(int m, int n)
    {
        this.n = n;
        this.capacity = m * n;
        this.total = this.capacity;
    }

    public int[] Flip()
    {
        int r = rng.Next(total);
        total--;
        map ??= new Dictionary<int, int>();

        int x = map.TryGetValue(r, out int mappedR) ? mappedR : r;

        if (r != total)
        {
            map[r] = map.TryGetValue(total, out int mappedTotal) ? mappedTotal : total;
        }

        map.Remove(total);
        return new int[] { x / n, x % n };
    }

    public void Reset()
    {
        total = capacity;
        map?.Clear();
    }
}