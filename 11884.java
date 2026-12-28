class Solution {
    public int twoEggDrop(int n) {
        return (int) Math.ceil((-1.0 + Math.sqrt(1.0 + 8.0 * n)) / 2.0);
    }
}