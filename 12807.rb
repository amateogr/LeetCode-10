def insert_greatest_common_divisors(head)
  curr = head
  while curr && curr.next
    nxt = curr.next
    curr.next = ListNode.new(curr.val.gcd(nxt.val), nxt)
    curr = nxt
  end
  head
end
