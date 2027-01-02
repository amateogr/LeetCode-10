public class Solution
{
    private readonly int[] _prefix;
    private readonly int _total;

    public Solution(int[] w)
    {
        _prefix = new int[w.Length];
        int sum = 0;
        for (int i = 0; i < w.Length; i++)
        {
            sum += w[i];
            _prefix[i] = sum;
        }
        _total = sum;
    }

    public int PickIndex()
    {
        int target = Random.Shared.Next(_total) + 1;
        int left = 0;
        int right = _prefix.Length - 1;
        while (left < right)
        {
            int mid = left + ((right - left) >> 1);
            if (_prefix[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }
        return left;
    }
}