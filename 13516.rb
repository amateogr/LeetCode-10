def find_closest(x, y, z)
  dx = x - z
  dx = -dx if dx < 0
  dy = y - z
  dy = -dy if dy < 0
  return 1 if dx < dy
  return 2 if dy < dx
  0
end