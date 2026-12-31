public class Solution {
    public int GetXORSum(int[] arr1, int[] arr2) {
        int xor1 = 0;
        for (int i = 0; i < arr1.Length; i++) {
            xor1 ^= arr1[i];
        }

        int xor2 = 0;
        for (int i = 0; i < arr2.Length; i++) {
            xor2 ^= arr2[i];
        }

        return xor1 & xor2;
    }
}