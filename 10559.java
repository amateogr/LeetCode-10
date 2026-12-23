class Solution {
    public int maxDepth(Node root) {
        if (root == null) return 0;
        Deque<Node> q = new ArrayDeque<>();
        q.add(root);
        int depth = 0;
        while (!q.isEmpty()) {
            depth++;
            for (int i = q.size(); i > 0; i--) {
                q.addAll(q.poll().children);
            }
        }
        return depth;
    }
}