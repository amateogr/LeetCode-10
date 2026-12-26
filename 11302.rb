def deepest_leaves_sum(root)
  level = [root]
  sum = 0

  until level.empty?
    sum = 0
    next_level = []

    level.each do |node|
      sum += node.val
      next_level << node.left if node.left
      next_level << node.right if node.right
    end

    level = next_level
  end

  sum
end