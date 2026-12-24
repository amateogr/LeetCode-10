def bst_to_gst(root)
  sum = 0
  curr = root

  until curr.nil?
    if curr.right.nil?
      sum += curr.val
      curr.val = sum
      curr = curr.left
    else
      succ = curr.right
      succ = succ.left until succ.left.nil? || succ.left == curr

      if succ.left.nil?
        succ.left = curr
        curr = curr.right
      else
        succ.left = nil
        sum += curr.val
        curr.val = sum
        curr = curr.left
      end
    end
  end

  root
end