def average_of_subtree(root)
  count_match = 0

  dfs = lambda do |node|
    return [0, 0] unless node

    left_sum, left_count = dfs.call(node.left)
    right_sum, right_count = dfs.call(node.right)

    sum = left_sum + right_sum + node.val
    count = left_count + right_count + 1
    count_match += 1 if sum / count == node.val

    [sum, count]
  end

  dfs.call(root)
  count_match
end