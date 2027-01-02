public class Solution
{
    public long LargestSquareArea(int[][] bottomLeft, int[][] topRight)
    {
        int n = bottomLeft.Length;
        int maxSide = 0;

        for (int i = 0; i < n; i++)
        {
            int[] blI = bottomLeft[i];
            int[] trI = topRight[i];
            int ax = blI[0], ay = blI[1];
            int bx = trI[0], by = trI[1];

            if (bx - ax <= maxSide || by - ay <= maxSide)
            {
                continue;
            }

            for (int j = i + 1; j < n; j++)
            {
                int[] blJ = bottomLeft[j];
                int[] trJ = topRight[j];

                int left = ax > blJ[0] ? ax : blJ[0];
                int right = bx < trJ[0] ? bx : trJ[0];
                int width = right - left;
                if (width <= maxSide)
                {
                    continue;
                }

                int bottom = ay > blJ[1] ? ay : blJ[1];
                int top = by < trJ[1] ? by : trJ[1];
                int height = top - bottom;
                if (height <= maxSide)
                {
                    continue;
                }

                maxSide = width < height ? width : height;
            }
        }

        return (long)maxSide * maxSide;
    }
}