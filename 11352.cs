public class ProductOfNumbers
{
    private readonly List<int> _prefix = [1];

    public ProductOfNumbers()
    {
    }

    public void Add(int num)
    {
        if (num == 0)
        {
            _prefix.Clear();
            _prefix.Add(1);
            return;
        }

        _prefix.Add(_prefix[^1] * num);
    }

    public int GetProduct(int k)
    {
        int n = _prefix.Count;
        if (k >= n)
        {
            return 0;
        }

        return _prefix[^1] / _prefix[n - 1 - k];
    }
}