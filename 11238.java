import java.util.AbstractList;
import java.util.List;

class Solution {
    public List<Integer> circularPermutation(int n, int start) {
        int size = 1 << n;
        return new AbstractList<Integer>() {
            @Override
            public Integer get(int index) {
                return start ^ index ^ (index >> 1);
            }

            @Override
            public int size() {
                return size;
            }
        };
    }
}