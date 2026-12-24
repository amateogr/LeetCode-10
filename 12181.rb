def merge_nodes(head)
  tail = head
  curr = head.next
  sum = 0

  while curr
    if curr.val == 0
      tail.val = sum
      tail.next = curr.next ? curr : nil
      tail = curr
      sum = 0
    else
      sum += curr.val
    end
    curr = curr.next
  end

  head
end