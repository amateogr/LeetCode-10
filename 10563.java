class Solution {
    private int tilt;

    public int findTilt(TreeNode root) {
        tilt = 0;
        subtreeSum(root);
        return tilt;
    }

    private int subtreeSum(TreeNode node) {
        if (node == null) return 0;
        int left = subtreeSum(node.left);
        int right = subtreeSum(node.right);
        tilt += Math.abs(left - right);
        return node.val + left + right;
    }
}