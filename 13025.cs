public class Solution
{
    public int NumberOfPairs(int[][] points)
    {
        int n = points.Length;
        Array.Sort(points, static (a, b) =>
        {
            int cmp = a[0].CompareTo(b[0]);
            return cmp != 0 ? cmp : b[1].CompareTo(a[1]);
        });

        int count = 0;
        for (int i = 0; i < n; i++)
        {
            int yA = points[i][1];
            int maxY = int.MinValue;

            for (int j = i + 1; j < n; j++)
            {
                int yB = points[j][1];
                if (yB <= yA && yB > maxY)
                {
                    count++;
                    maxY = yB;
                    if (maxY == yA)
                    {
                        break;
                    }
                }
            }
        }

        return count;
    }
}