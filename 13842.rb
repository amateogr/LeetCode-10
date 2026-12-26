def toggle_light_bulbs(bulbs)
  mask = 0
  bulbs.each { |b| mask ^= 1 << b }
  (1..100).select { |b| mask[b] == 1 }
end
