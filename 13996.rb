def can_reach(start, target)
  (start[0] + start[1] - target[0] - target[1]).even?
end