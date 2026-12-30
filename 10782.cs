using System;
using System.Numerics;

public class Solution {
    public int MovesToChessboard(int[][] board) {
        int n = board.Length;
        uint rowMask = 0;
        uint colMask = 0;

        for (int i = 0; i < n; i++) {
            rowMask = (rowMask << 1) | (uint)board[0][i];
            colMask = (colMask << 1) | (uint)board[i][0];
        }

        uint fullMask = (1u << n) - 1;
        uint revRowMask = fullMask ^ rowMask;
        uint revColMask = fullMask ^ colMask;

        int rowCount = 0;
        int colCount = 0;

        for (int i = 0; i < n; i++) {
            uint curRow = 0;
            uint curCol = 0;
            int[] row = board[i];

            for (int j = 0; j < n; j++) {
                curRow = (curRow << 1) | (uint)row[j];
                curCol = (curCol << 1) | (uint)board[j][i];
            }

            if (curRow == rowMask) {
                rowCount++;
            } else if (curRow != revRowMask) {
                return -1;
            }

            if (curCol == colMask) {
                colCount++;
            } else if (curCol != revColMask) {
                return -1;
            }
        }

        int half = n >> 1;
        if (rowCount < half || rowCount > half + 1 || colCount < half || colCount > half + 1) {
            return -1;
        }

        uint alt1 = 0x55555555u & fullMask;
        uint alt2 = fullMask ^ alt1;

        int rowSwap = GetSwaps(rowMask, alt1, alt2, n);
        int colSwap = GetSwaps(colMask, alt1, alt2, n);

        return (rowSwap == -1 || colSwap == -1) ? -1 : rowSwap + colSwap;
    }

    private static int GetSwaps(uint mask, uint alt1, uint alt2, int n) {
        int ones = BitOperations.PopCount(mask);
        int half = n >> 1;

        if ((n & 1) == 1) {
            if (ones == half + 1) {
                int diff = BitOperations.PopCount(mask ^ alt1);
                return (diff & 1) == 0 ? diff >> 1 : -1;
            }
            if (ones == half) {
                int diff = BitOperations.PopCount(mask ^ alt2);
                return (diff & 1) == 0 ? diff >> 1 : -1;
            }
            return -1;
        }

        if (ones != half) {
            return -1;
        }

        int diff1 = BitOperations.PopCount(mask ^ alt1);
        int diff2 = BitOperations.PopCount(mask ^ alt2);
        return Math.Min(diff1, diff2) >> 1;
    }
}